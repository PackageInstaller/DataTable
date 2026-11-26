using System;

namespace Lens.Framework.Managers;

[Flags]
public enum MessageFlag : byte
{
	None = 0,
	Compress = 1,
	Encrypt = 2,
	GCMEncrypt = 4
}
