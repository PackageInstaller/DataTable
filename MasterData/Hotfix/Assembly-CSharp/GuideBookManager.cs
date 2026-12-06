using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

public class GuideBookManager : IDisposable
{
	private List<int> _getRewardIdList = new List<int>();

	private List<ProtoData_Item> _gettedRewardList = new List<ProtoData_Item>();

	private GuideBookManager()
	{
	}

	public void Dispose()
	{
		_getRewardIdList.Clear();
	}

	public bool IsGuideBookRewardGetted(int guideBookId)
	{
		if (_getRewardIdList.Contains(guideBookId))
		{
			return true;
		}
		return false;
	}

	public void UpdateGuideBookGettedIdList(int[] list)
	{
		_getRewardIdList = new List<int>(list);
	}

	public void RequestGetGuideBookReward(int guideBookId)
	{
		string url = Proto_GuideBook_GetReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_GuideBook_GetReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				_getRewardIdList.Add(guideBookId);
				_gettedRewardList.AddRange(proto.DATA);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				Singleton<RedManager>.Get().RemoveGuidebookRewardRed(guideBookId);
				Singleton<SignalManager>.Get().Find<RedUpdate_GuideBook_RewardGet>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Notice_ReadNewNotice>()?.Invoke();
			}
		}, new int[1] { guideBookId });
	}

	public void ShowRewardList()
	{
		if (_gettedRewardList.Count > 0)
		{
			List<ProtoData_Item> list = MergeSameItem(_gettedRewardList);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(list.ToArray());
			_gettedRewardList.Clear();
		}
	}

	private List<ProtoData_Item> MergeSameItem(List<ProtoData_Item> itemList)
	{
		if (itemList != null)
		{
			Dictionary<int, ProtoData_Item> dictionary = new Dictionary<int, ProtoData_Item>();
			List<ProtoData_Item> list = new List<ProtoData_Item>();
			for (int i = 0; i < itemList.Count; i++)
			{
				ProtoData_Item protoData_Item = itemList.get_Item(i);
				if (protoData_Item == null || protoData_Item.Csv == null)
				{
					continue;
				}
				if (protoData_Item.Csv.overlap > 1)
				{
					if (!dictionary.ContainsKey(protoData_Item.cItemId))
					{
						dictionary.Add(protoData_Item.cItemId, protoData_Item);
					}
					else
					{
						dictionary.get_Item(protoData_Item.cItemId).itemNum += protoData_Item.itemNum;
					}
				}
				else
				{
					list.Add(protoData_Item);
				}
			}
			{
				foreach (KeyValuePair<int, ProtoData_Item> item in dictionary)
				{
					list.Add(item.Value);
				}
				return list;
			}
		}
		return null;
	}
}
