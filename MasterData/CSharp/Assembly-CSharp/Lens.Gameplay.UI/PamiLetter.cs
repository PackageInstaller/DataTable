using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PamiLetter : IStoreData<PamiMailLetterContent>, IComparable<PamiLetter>
{
	internal bool latestRead;

	public int guid { get; private set; }

	public int letterId { get; private set; }

	public int groupId { get; private set; }

	public int groupOrder { get; private set; }

	public List<PamiLetterText> textList { get; } = new List<PamiLetterText>();

	public uint timestamp { get; private set; }

	public List<int> rewardClaimed { get; } = new List<int>();

	public bool redDot { get; private set; }

	public (uint, uint)[] args { get; private set; }

	public void Populate(PamiMailLetterContent data)
	{
		guid = (int)data.mailId;
		letterId = (int)data.mailId;
		TDPamiLetterList data2 = TDBaseTable<TDPamiLetterListTable, TDPamiLetterList, int>.GetData(letterId);
		groupId = data2.groupId;
		groupOrder = data2.order;
		latestRead = data.latestRead;
		timestamp = data.timestamp + (uint)data2.time;
		int num = data.rewards?.Length ?? 0;
		for (int i = 0; i < num; i++)
		{
			int item = (int)data.rewards[i];
			if (!rewardClaimed.Contains(item))
			{
				rewardClaimed.Add(item);
			}
		}
		List<ExtraInfo> list = data.args;
		if (list != null && list.Count > 0)
		{
			if (data.args.Count != args?.Length)
			{
				args = new (uint, uint)[data.args.Count];
			}
			for (int j = 0; j < data.args.Count; j++)
			{
				ExtraInfo extraInfo = data.args.get_Item(j);
				args[j] = (extraInfo.attrId, extraInfo.val);
			}
		}
		else
		{
			args = null;
		}
		TrySyncSpecialMonsterToMapStore();
		double nowServer = TimeUtility.NowServer;
		for (int k = 0; k < data.replies.Count; k++)
		{
			PamiLetterText pamiLetterText = default;
			pamiLetterText.Populate(data.replies.get_Item(k), timestamp);
			if (nowServer < (double)pamiLetterText.timestamp)
			{
				AzurWorld.PamiMgr.AddPendingText(this, pamiLetterText, (float)((double)pamiLetterText.timestamp - nowServer));
				latestRead = true;
				continue;
			}
			int num2 = textList.IndexOf(pamiLetterText);
			if (num2 >= 0)
			{
				textList.set_Item(num2, pamiLetterText);
				continue;
			}
			for (num2 = 0; num2 < textList.Count && textList.get_Item(num2).timestamp < pamiLetterText.timestamp; num2++)
			{
			}
			textList.Insert(num2, pamiLetterText);
		}
		RefreshRedDot();
	}

	private void TrySyncSpecialMonsterToMapStore()
	{
		if (groupId == 201 && args != null && args.Length >= 5)
		{
			Vector3 pos = Vector3.zero;
			if (args.Length >= 8)
			{
				pos = new Vector3((float)args[5].Item1 / 100f, (float)args[6].Item1 / 100f, (float)args[7].Item1 / 100f);
			}
			StoreManager.GetStore<MapStore>().UpsertSpecialMonsterFromMail(args[0].Item1, args[1].Item1, args[4].Item1, args[2].Item1, pos);
		}
	}

	public void RefreshRedDot()
	{
		redDot = false;
		for (int i = 0; i < textList.Count; i++)
		{
			PamiLetterText value = textList.get_Item(i);
			value.SetFlag(this);
			textList.set_Item(i, value);
			if (value.flag != PamiLetterTextFlag.None)
			{
				redDot = true;
			}
		}
	}

	internal bool ApplyReply(int textGuid, int selectedReplyId)
	{
		for (int i = 0; i < textList.Count; i++)
		{
			PamiLetterText value = textList.get_Item(i);
			if (value.guid == textGuid)
			{
				value.SetReply(selectedReplyId);
				textList.set_Item(i, value);
				latestRead = true;
				RefreshRedDot();
				return true;
			}
		}
		return false;
	}

	internal void ApplyRead()
	{
		latestRead = true;
		RefreshRedDot();
	}

	internal bool ApplyReward(int textGuid)
	{
		for (int i = 0; i < textList.Count; i++)
		{
			if (textList.get_Item(i).guid == textGuid)
			{
				if (!rewardClaimed.Contains(textGuid))
				{
					rewardClaimed.Add(textGuid);
				}
				RefreshRedDot();
				return true;
			}
		}
		return false;
	}

	public string GetKiboAreaName(int argIndex)
	{
		if (args == null || args.Length <= argIndex)
		{
			return string.Empty;
		}
		List<int> allArea = TDWorldAreaTable.GetAllArea((int)args[argIndex].Item1);
		int num = allArea.get_Item(0);
		for (int i = 1; i < allArea.Count; i++)
		{
			num = Math.Min(num, allArea.get_Item(i));
		}
		return TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(num).name.value ?? string.Empty;
	}

	public uint GetKiboTimestamp(int argIndex)
	{
		if (args == null || args.Length <= argIndex)
		{
			return 0u;
		}
		return args[argIndex].Item1;
	}

	public string GetKiboPetName(int argIndex)
	{
		if (args == null || args.Length <= argIndex)
		{
			return string.Empty;
		}
		return TDBaseTable<TDPetTable, TDPet, int>.GetData((int)args[argIndex].Item1).name.value ?? string.Empty;
	}

	public int CompareTo(PamiLetter other)
	{
		if (this == other)
		{
			return 0;
		}
		if (other == null)
		{
			return 1;
		}
		int num = timestamp.CompareTo(other.timestamp);
		if (num != 0)
		{
			return num;
		}
		return guid.CompareTo(other.guid);
	}
}
