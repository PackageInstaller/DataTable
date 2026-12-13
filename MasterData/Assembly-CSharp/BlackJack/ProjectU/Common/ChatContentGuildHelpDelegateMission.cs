using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildHelpDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024pdA;

	[CompilerGenerated]
	private string _0024PdA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024pdA;
		}
		[CompilerGenerated]
		set
		{
			_0024pdA = value;
		}
	}

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024PdA;
		}
		[CompilerGenerated]
		set
		{
			_0024PdA = value;
		}
	}
}
