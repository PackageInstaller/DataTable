using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvScenarioPageData
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public AdvScenarioPageData _003C_003E4__this;

		public AdvDataManager dataManager;

		public _003C_003Ec__DisplayClass38_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CGetJumpScenarioLabelDataList_003Eb__0(AdvCommand command)
		{
			string[] jumpLabels = command.GetJumpLabels();
			if (jumpLabels != null)
			{
				string[] array = jumpLabels;
				foreach (string scenarioLabel in array)
				{
					_003C_003E4__this.JumpLabelList.Add(dataManager.FindScenarioLabelData(scenarioLabel));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public AdvScenarioPageData _003C_003E4__this;

		public AdvDataManager dataManager;

		public _003C_003Ec__DisplayClass39_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CGetAutoJumpLabels_003Eb__0(AdvCommand command)
		{
			string[] jumpLabels = command.GetJumpLabels();
			if (jumpLabels != null && (command is AdvCommandJump || command is AdvCommandJumpRandom || command is AdvCommandJumpSubroutine || command is AdvCommandJumpSubroutineRandom))
			{
				string[] array = jumpLabels;
				foreach (string scenarioLabel in array)
				{
					_003C_003E4__this.AutoJumpLabelList.Add(dataManager.FindScenarioLabelData(scenarioLabel));
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public AdvDataManager dataManager;

		public _003C_003Ec__DisplayClass40_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CDownload_003Eb__0(AdvCommand item)
		{
			item.Download(dataManager);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public HashSet<AssetFile> fileSet;

		public Action<AssetFile> _003C_003E9__0;

		public _003C_003Ec__DisplayClass42_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CAddToFileSet_003Eb__0(AssetFile item)
		{
			fileSet.Add(item);
		}
	}

	public List<AdvCommand> CommandList { get; private set; }

	public List<AdvCommandText> TextDataList { get; private set; }

	public AdvScenarioLabelData ScenarioLabelData { get; private set; }

	private List<AdvScenarioLabelData> JumpLabelList { get; set; }

	private List<AdvScenarioLabelData> AutoJumpLabelList { get; set; }

	public int PageNo { get; private set; }

	public string MessageWindowName { get; set; }

	internal int IndexTextTopCommand { get; private set; }

	internal bool EnableSave { get; private set; }

	public bool IsEmptyText => TextDataList.Count <= 0;

	public AdvScenarioPageData(AdvScenarioLabelData scenarioLabelData, int pageNo, List<AdvCommand> commandList)
	{
		TextDataList = new List<AdvCommandText>();
		ScenarioLabelData = scenarioLabelData;
		PageNo = pageNo;
		CommandList = commandList;
	}

	internal void Init()
	{
		CommandList.ForEach((AdvCommand command) =>
		{
			command.InitFromPageData(this);
		});
		EnableSave = true;
		for (int num = 0; num < CommandList.Count; num++)
		{
			if (CommandList.get_Item(num).IsTypePage())
			{
				IndexTextTopCommand = num;
				break;
			}
		}
	}

	public List<AdvScenarioLabelData> GetJumpScenarioLabelDataList(AdvDataManager dataManager)
	{
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass38_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.dataManager = dataManager;
		if (JumpLabelList != null)
		{
			return JumpLabelList;
		}
		JumpLabelList = new List<AdvScenarioLabelData>();
		CommandList.ForEach((AdvCommand command) =>
		{
			string[] jumpLabels = command.GetJumpLabels();
			if (jumpLabels != null)
			{
				string[] array = jumpLabels;
				foreach (string scenarioLabel in array)
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.JumpLabelList.Add(CS_0024_003C_003E8__locals4.dataManager.FindScenarioLabelData(scenarioLabel));
				}
			}
		});
		return JumpLabelList;
	}

	internal List<AdvScenarioLabelData> GetAutoJumpLabels(AdvDataManager dataManager)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.dataManager = dataManager;
		if (AutoJumpLabelList != null)
		{
			return AutoJumpLabelList;
		}
		AutoJumpLabelList = new List<AdvScenarioLabelData>();
		CommandList.ForEach((AdvCommand command) =>
		{
			string[] jumpLabels = command.GetJumpLabels();
			if (jumpLabels != null && (command is AdvCommandJump || command is AdvCommandJumpRandom || command is AdvCommandJumpSubroutine || command is AdvCommandJumpSubroutineRandom))
			{
				string[] array = jumpLabels;
				foreach (string scenarioLabel in array)
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.AutoJumpLabelList.Add(CS_0024_003C_003E8__locals4.dataManager.FindScenarioLabelData(scenarioLabel));
				}
			}
		});
		return AutoJumpLabelList;
	}

	public void Download(AdvDataManager dataManager)
	{
		_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass40_0();
		CS_0024_003C_003E8__locals2.dataManager = dataManager;
		CommandList.ForEach((AdvCommand item) =>
		{
			item.Download(CS_0024_003C_003E8__locals2.dataManager);
		});
	}

	public AdvCommand GetCommand(int index)
	{
		if (index >= CommandList.Count)
		{
			return null;
		}
		return CommandList.get_Item(index);
	}

	public void AddToFileSet(HashSet<AssetFile> fileSet)
	{
		_003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass42_0();
		CS_0024_003C_003E8__locals2.fileSet = fileSet;
		foreach (AdvCommand command in CommandList)
		{
			if (command.IsExistLoadFile())
			{
				command.LoadFileList.ForEach((AssetFile item) =>
				{
					CS_0024_003C_003E8__locals2.fileSet.Add(item);
				});
			}
		}
	}

	internal void AddTextData(AdvCommandText command)
	{
		TextDataList.Add(command);
	}

	internal void ChangeTextDataOnCreateEntity(int index, AdvCommandText entity)
	{
		if (TextDataList.Count < index)
		{
			Debug.LogError("  Index error On CreateEntity ");
		}
		else
		{
			TextDataList.set_Item(index, entity);
		}
	}

	internal void InitMessageWindowName(AdvCommand command, string messageWindowName)
	{
		if (!string.IsNullOrEmpty(messageWindowName))
		{
			if (string.IsNullOrEmpty(MessageWindowName))
			{
				MessageWindowName = messageWindowName;
			}
			else if (MessageWindowName != messageWindowName)
			{
				MessageWindowName = messageWindowName;
			}
		}
	}

	internal bool CheckSkipByLocalize()
	{
		if (TextDataList.Count <= 0)
		{
			return false;
		}
		LanguageManagerBase instance = LanguageManagerBase.Instance;
		if (instance == null)
		{
			return false;
		}
		if (TextDataList.Count == 1 && TextDataList.get_Item(0).CheckSkipPage())
		{
			return true;
		}
		if (instance.BlankTextType != LanguageBlankTextType.AllowBlankText)
		{
			return false;
		}
		foreach (AdvCommandText textData in TextDataList)
		{
			if (!textData.CheckSkipByLocalize())
			{
				return false;
			}
		}
		return true;
	}

	internal bool EnableSaveTextTop(AdvCommand command)
	{
		if (command == null)
		{
			return false;
		}
		if (!EnableSave)
		{
			return false;
		}
		if (command == GetCommand(0))
		{
			return false;
		}
		return command == CommandList.get_Item(IndexTextTopCommand);
	}

	internal int GetIfSkipCommandIndex(int index)
	{
		for (int i = index; i < CommandList.Count; i++)
		{
			AdvCommand advCommand = CommandList.get_Item(i);
			if (!advCommand.IsIfCommand)
			{
				continue;
			}
			if (advCommand.GetType() == typeof(AdvCommandIf))
			{
				return index;
			}
			for (int j = index + 1; j < CommandList.Count; j++)
			{
				if (CommandList.get_Item(j).GetType() == typeof(AdvCommandEndIf))
				{
					return j;
				}
			}
		}
		return index;
	}

	public bool ExistsWindowInitCommand()
	{
		foreach (AdvCommand command in CommandList)
		{
			if (command is AdvCommandText)
			{
				return false;
			}
			if (command is AdvCommandMessageWindowInit)
			{
				return true;
			}
		}
		return false;
	}
}
