using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DPageData
{
	public string id;

	public List<AVG3DCommandBase> commands = new List<AVG3DCommandBase>();

	public List<string> nextPageIds = new List<string>();

	public void NCDKBOFLDBN(AVG3DCommandBase IPGDKGJKDNO)
	{
		commands.Add(IPGDKGJKDNO);
	}

	public void ADOBOKOFNLP(AVG3DPageData JPOCADNPBHI)
	{
		nextPageIds.Add(JPOCADNPBHI.id);
	}

	public void CNDNCNFMOCB(List<AVG3DCommandBase> FLJNDKADJAK)
	{
		commands.AddRange(FLJNDKADJAK);
	}

	public void ADOBOKOFNLP(string DDDBJCFCICI)
	{
		nextPageIds.Add(DDDBJCFCICI);
	}
}
