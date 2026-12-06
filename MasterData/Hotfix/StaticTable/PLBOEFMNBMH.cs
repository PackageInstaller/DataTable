using System;

[Flags]
public enum PLBOEFMNBMH
{
	Normal = 0,
	MagicForbidden = 1,
	TriggerForbidden = 2,
	MultiForbidden = MagicForbidden | TriggerForbidden
}
