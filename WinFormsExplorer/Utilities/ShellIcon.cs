using System.Runtime.InteropServices;
namespace WinFormsExplorer.Utilities
{
    public class StockIconsIconHelper
    {
        // Define the STOCKICONID enum (a subset of what's available)
        // This enum requires Windows Vista or later.
        private enum SHSTOCKICONID : uint
        {
            SIID_FOLDER = 3,         // Closed folder icon
            SIID_OPENFOLDER = 4,     // Open folder icon
            SIID_DRIVEFIXED = 8,     // Fixed drive icon (e.g., hard drive)
            SIID_CDROM = 15,         // CD-ROM drive icon
            SIID_DRIVEREMOVABLE = 7, // Removable drive icon (e.g., USB stick)
            SIID_DRIVENETWORK = 9,   // Network drive icon
                                     //SIID_DRIVENETWORKDISCONNECTED = 10, // Disconnected network drive icon
                                     // Add other stock icons as needed
            SIID_DOCNOASSOC = 10, // Document (no association)
            SIID_APPLICATION = 14, // Application icon
        }


        // Define the SHGSI_FLAGS enum
        private enum SHGSI_FLAGS : uint
        {
            //SHGSI_ICONLOCATION = 0,    // Not used here, but part of enum
            SHGSI_SMALLICON = 0x000000001, // Get small version of the icon (16x16)
            SHGSI_LARGEICON = 0x000000000, // Get large version of the icon (32x32)
            SHGSI_ICON = 0x000000100,  // Get icon (must be combined with other flags)
            SHGSI_SHELLICONSIZE = 0x000000004, // Get the default shell size of the icon (based on system settings)
                                               // Note: SHGSI_SMALLICON/LARGEICON are usually preferred for explicit control.

            SHGFI_USEFILEATTRIBUTES = 0x000000010,
            FILE_ATTRIBUTE_NORMAL = 0x00000080,
        }

        // Structure that contains information about a stock icon
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHSTOCKICONINFO
        {
            public uint cbSize;
            public IntPtr hIcon;
            public int iSysImageIndex;
            public int iIcon; // Index in the image list (not typically used directly here)
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szPath; // Path to the icon file
        }

        // DllImport for SHGetStockIconInfo
        // Available from Windows Vista onwards.
        [DllImport("shell32.dll", SetLastError = false)]
        private static extern int SHGetStockIconInfo(
            SHSTOCKICONID siid,
            SHGSI_FLAGS uFlags,
            ref SHSTOCKICONINFO psii
        );

        // DllImport for DestroyIcon to clean up the icon handle
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        /// <summary>
        /// Retrieves a Windows stock folder icon using SHGetStockIconInfo.
        /// This is the recommended and most robust method for Windows Vista and later.
        /// </summary>
        /// <param name="isSmall">True for a small icon (16x16), false for a large icon (32x32).</param>
        /// <param name="isOpen">
        ///   True for the "open" folder icon (SIID_OPENFOLDER), false for the "closed" folder icon (SIID_FOLDER).
        /// </param>
        /// <returns>The specified folder icon, or null if not found.</returns>
        public static Icon? GetWindowsFolderIcon(bool isSmall, bool isOpen)
        {
            SHSTOCKICONINFO sii = new()
            {
                cbSize = (uint)Marshal.SizeOf(typeof(SHSTOCKICONINFO)) // Must set cbSize
            };

            SHGSI_FLAGS flags = SHGSI_FLAGS.SHGSI_ICON; // Always get the icon

            if( isSmall )
            {
                flags |= SHGSI_FLAGS.SHGSI_SMALLICON;
            }
            else
            {
                flags |= SHGSI_FLAGS.SHGSI_LARGEICON;
            }

            SHSTOCKICONID iconId = isOpen ? SHSTOCKICONID.SIID_OPENFOLDER : SHSTOCKICONID.SIID_FOLDER;

            // Call SHGetStockIconInfo
            int hresult = SHGetStockIconInfo(iconId, flags, ref sii);

            if( hresult == 0 ) // S_OK
            {
                if( sii.hIcon != IntPtr.Zero )
                {
                    try
                    {
                        // Create an Icon object from the returned handle
                        Icon icon = Icon.FromHandle(sii.hIcon);
                        // Return a clone to ensure the original icon handle can be disposed later.
                        return (Icon)icon.Clone();
                    }
                    finally
                    {
                        // Destroy the icon handle to prevent memory leaks.
                        // SHGetStockIconInfo returns an icon handle that needs to be released.
                        DestroyIcon(sii.hIcon);
                    }
                }
            }

            return null; // Return null if the icon could not be retrieved
        }

        public static Icon? GetGenericFileIcon(bool isSmall)
        {
            SHSTOCKICONINFO sii = new()
            {
                cbSize = (uint)Marshal.SizeOf(typeof(SHSTOCKICONINFO)) // Must set cbSize
            };

            SHGSI_FLAGS flags = SHGSI_FLAGS.SHGSI_ICON; // Always get the icon

            if( isSmall )
            {
                flags |= SHGSI_FLAGS.SHGSI_SMALLICON;
            }
            else
            {
                flags |= SHGSI_FLAGS.SHGSI_LARGEICON;
            }

            SHSTOCKICONID iconId = SHSTOCKICONID.SIID_DOCNOASSOC;

            // Call SHGetStockIconInfo
            int hresult = SHGetStockIconInfo(iconId, flags, ref sii);

            if( hresult == 0 ) // S_OK
            {
                if( sii.hIcon != IntPtr.Zero )
                {
                    try
                    {
                        // Create an Icon object from the returned handle
                        Icon icon = Icon.FromHandle(sii.hIcon);
                        // Return a clone to ensure the original icon handle can be disposed later.
                        return (Icon)icon.Clone();
                    }
                    finally
                    {
                        // Destroy the icon handle to prevent memory leaks.
                        // SHGetStockIconInfo returns an icon handle that needs to be released.
                        DestroyIcon(sii.hIcon);
                    }
                }
            }

            return null; // Return null if the icon could not be retrieved
        }

        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        // DllImport for SHGetFileInfo
        [DllImport("shell32.dll", CharSet = CharSet.Auto)] // CharSet.Auto for flexibility
        private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, SHGSI_FLAGS uFlags);
        public static Icon? GetFileIcon(string fileFullName, bool isSmall)
        {
            SHFILEINFO shfi = new();
            SHGSI_FLAGS flags = SHGSI_FLAGS.SHGSI_ICON | SHGSI_FLAGS.SHGFI_USEFILEATTRIBUTES; // Always get the icon and use file attributes

            if( isSmall )
            {
                flags |= SHGSI_FLAGS.SHGSI_SMALLICON;
            }
            else
            {
                flags |= SHGSI_FLAGS.SHGSI_LARGEICON;
            }

            // Check if the file exists. If it doesn't, SHGetFileInfo can still provide
            // a default icon based on the extension if SHGFI_USEFILEATTRIBUTES is used.
            // However, for best results, provide a path to an existing file.
            // For demonstration, we can use a dummy path if the file doesn't exist,
            // but for real applications, ensure the path points to an actual file.

            // If the file exists, use its path. Otherwise, use a dummy path with the extension
            // to get the default icon for that file type.
            string pathForIconRetrieval = fileFullName;
            if( !File.Exists(fileFullName) )
            {
                // For a non-existent file, we still want the icon based on its extension.
                // SHGetFileInfo can do this with SHGFI_USEFILEATTRIBUTES and FILE_ATTRIBUTE_NORMAL.
                // We'll construct a dummy path with the correct extension.
                string extension = Path.GetExtension(fileFullName);
                pathForIconRetrieval = "dummy" + extension; // Just the extension matters for the icon lookup
            }


            // dwFileAttributes determines how the path is interpreted.
            // For files, we use FILE_ATTRIBUTE_NORMAL.
            IntPtr hIcon = SHGetFileInfo(
                pathForIconRetrieval,
                (uint)SHGSI_FLAGS.FILE_ATTRIBUTE_NORMAL,
                ref shfi,
                (uint)Marshal.SizeOf(shfi),
                flags
            );

            if( hIcon != IntPtr.Zero )
            {
                try
                {
                    Icon icon = Icon.FromHandle(shfi.hIcon);
                    return (Icon)icon.Clone();
                }
                finally
                {
                    DestroyIcon(shfi.hIcon);
                }
            }

            return null; // Icon could not be retrieved
        }


        public enum DriveIconType
        {
            Fixed,         // Hard drive
            CDROM,         // CD/DVD/Blu-ray drive
            Removable,     // USB stick, external HDD
            Network,       // Connected network drive
            NetworkDisconnected // Disconnected network drive
        }

        public static Icon? GetDriveIcon(DriveIconType type, bool isSmall)
        {
            SHSTOCKICONINFO sii = new()
            {
                cbSize = (uint)Marshal.SizeOf(typeof(SHSTOCKICONINFO))
            };

            SHGSI_FLAGS flags = SHGSI_FLAGS.SHGSI_ICON;

            if( isSmall )
            {
                flags |= SHGSI_FLAGS.SHGSI_SMALLICON;
            }
            else
            {
                flags |= SHGSI_FLAGS.SHGSI_LARGEICON;
            }

            SHSTOCKICONID iconId;
            switch( type )
            {
                case DriveIconType.Fixed:
                    iconId = SHSTOCKICONID.SIID_DRIVEFIXED;
                    break;
                case DriveIconType.CDROM:
                    iconId = SHSTOCKICONID.SIID_CDROM;
                    break;
                case DriveIconType.Removable:
                    iconId = SHSTOCKICONID.SIID_DRIVEREMOVABLE;
                    break;
                case DriveIconType.Network:
                    iconId = SHSTOCKICONID.SIID_DRIVENETWORK;
                    break;
                //case DriveIconType.NetworkDisconnected:
                //    iconId = SHSTOCKICONID.SIID_DRIVENETWORKDISCONNECTED;
                //    break;
                default:
                    return null; // Unknown type
            }

            int hresult = SHGetStockIconInfo(iconId, flags, ref sii);

            if( hresult == 0 ) // S_OK
            {
                if( sii.hIcon != IntPtr.Zero )
                {
                    try
                    {
                        Icon icon = Icon.FromHandle(sii.hIcon);
                        return (Icon)icon.Clone();
                    }
                    finally
                    {
                        DestroyIcon(sii.hIcon);
                    }
                }
            }

            return null;
        }


    }

}