using System;

namespace GF.DarKov.AVG;

[Serializable]
public sealed class DarKovAVGBacklogEntry
{
	public NPKCMHBECDP Type;

	public string PageId;

	public string DisplayName;

	public string Text;

	public DarKovAVGBacklogEntry(NPKCMHBECDP PAPJDGEPNMB, string DDDBJCFCICI, string CDDHFHBBCMD, string EFAOABPGIJN)
	{
		Type = PAPJDGEPNMB;
		PageId = DDDBJCFCICI ?? string.Empty;
		DisplayName = CDDHFHBBCMD ?? string.Empty;
		Text = EFAOABPGIJN ?? string.Empty;
	}
}
