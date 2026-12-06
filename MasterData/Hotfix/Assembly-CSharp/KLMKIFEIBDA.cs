using System;

[Flags]
internal enum KLMKIFEIBDA : ulong
{
	FIRST_OPEN_REQUEST = 0x64uL,
	SESSION_REQUEST = 0x65uL,
	INAPP_EVENT_REQUEST = 0x66uL
}
