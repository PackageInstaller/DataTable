using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Main.Client;
using ProtoObject;
using UnityEngine;

namespace Model;

public class ModelRedDot : ModelBase
{
	[Flags]
	public enum eRoleRedType
	{
		Begin = 0,
		NewRole = 1,
		StageUp = 2,
		RoleSkin = 4,
		WeaponSkin = 8,
		End = NewRole | WeaponSkin
	}

	[Flags]
	public enum eActivityRedType
	{
		Begin = 0,
		NewAct = 1,
		NewTask = 2,
		GetReward = 4,
		Other = 8,
		End = NewAct | Other
	}

	private Dictionary<eRedDotUnit, RedDotUnitInfo> _redDotUnitInfoDic;

	private Dictionary<string, RedDotNode> _redDotNodeDic;

	private Dictionary<eRedDotUnit, List<string>> _redDotUnitNameMap;

	private Dictionary<eRedDotUnit, bool> _activeUnitMap = new Dictionary<eRedDotUnit, bool>();

	private const char Separator = '/';

	private List<string> mWordList;

	private RedDotManager RedDotManager => CSnap.Core.MonoSingleton<RedDotManager>.Instance;

	public RedDotNode RootNode { get; private set; }

	protected override void Ctor()
	{
		base.Ctor();
	}

	protected override void Dtor()
	{
		base.Dtor();
	}

	protected override void OnReset()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 2 || _redDotUnitInfoDic == null)
		{
			_redDotUnitInfoDic = new Dictionary<eRedDotUnit, RedDotUnitInfo>();
			_redDotNodeDic = new Dictionary<string, RedDotNode>();
			_redDotUnitNameMap = new Dictionary<eRedDotUnit, List<string>>();
			InitRedDotUnitInfo();
			InitRedDotTree();
		}
	}

	private RedDotNode GetRedDotNodeByName(string redDotName)
	{
		if (!_redDotNodeDic.TryGetValue(redDotName, out var value))
		{
			Debug.LogError("找不到红点名:" + redDotName + "的红点信息!");
		}
		return value;
	}

	public bool BindRedDotName(string redDotName, Action<int, eRedDotType> refreshDelegate, int param = 0)
	{
		RedDotNode redDotNodeByName = GetRedDotNodeByName(redDotName);
		if (redDotNodeByName == null)
		{
			Debug.LogError("找不到红点名:" + redDotName + "红点信息,绑定刷新失败!");
			return false;
		}
		bool flag = ((param != 0) ? redDotNodeByName.Bind_Mul(refreshDelegate, param) : redDotNodeByName.Bind(refreshDelegate));
		if (flag && redDotNodeByName.IsActiveCacheDirty)
		{
			CSnap.Core.MonoSingleton<RedDotManager>.Instance.MarkRedDotNodeDirty(redDotName);
		}
		return flag;
	}

	public void UnbindRedDotName(string redDotName, Action<int, eRedDotType> refreshDelegate, int param = 0)
	{
		RedDotNode redDotNodeByName = GetRedDotNodeByName(redDotName);
		if (redDotNodeByName == null)
		{
			Debug.LogError("找不到红点名:" + redDotName + "红点信息,解绑定失败!");
		}
		else if (param == 0)
		{
			redDotNodeByName.UnBind(refreshDelegate);
		}
		else
		{
			redDotNodeByName.UnBind_Mul(refreshDelegate, param);
		}
	}

	public void MarkRedDotUnitDirty(eRedDotUnit redDotUnit, int param = 0, bool notify = true)
	{
		RedDotManager.MarkRedDotUnitDirty(redDotUnit, param);
	}

	public int GetRedDotNumByName(string redDotName, int param = 0)
	{
		RedDotNode redDotNodeByName = GetRedDotNodeByName(redDotName);
		if (redDotNodeByName != null)
		{
			if (param == 0)
			{
				return redDotNodeByName.RedDotResult;
			}
			return redDotNodeByName.GetMulRes(param);
		}
		return 0;
	}

	private RedDotUnitInfo AddRedDotUnitInfo(eRedDotUnit eRedDotUnit, Func<int> caculateFunc, eRedDotScope scope = eRedDotScope.Lobby)
	{
		if (_redDotUnitInfoDic.TryGetValue(eRedDotUnit, out var value))
		{
			Debug.LogError("已添加红点运算单元:" + eRedDotUnit.ToString() + "的红点运算单元信息,请勿重复添加,添加失败!");
			return value;
		}
		value = new RedDotUnitInfo(eRedDotUnit, scope, caculateFunc);
		_redDotUnitInfoDic.Add(eRedDotUnit, value);
		return value;
	}

	private RedDotUnitInfo AddRedDotUnitInfo(eRedDotUnit eRedDotUnit, Func<int, int> caculateFunc, eRedDotScope scope = eRedDotScope.Lobby)
	{
		if (_redDotUnitInfoDic.TryGetValue(eRedDotUnit, out var value))
		{
			Debug.LogError("已添加红点运算单元:" + eRedDotUnit.ToString() + "的红点运算单元信息,请勿重复添加,添加失败!");
			return value;
		}
		value = new RedDotUnitInfo(eRedDotUnit, scope, caculateFunc);
		_redDotUnitInfoDic.Add(eRedDotUnit, value);
		return value;
	}

	public void CheckDirtyRedDotUnit(eRedDotUnit redDotUnit, int param)
	{
		if (redDotUnit == eRedDotUnit.NONE || !_redDotUnitInfoDic.ContainsKey(redDotUnit))
		{
			return;
		}
		RedDotUnitInfo redDotUnitInfo = _redDotUnitInfoDic.get_Item(redDotUnit);
		switch (redDotUnitInfo.RedDotScope)
		{
		case eRedDotScope.None:
			return;
		case eRedDotScope.Lobby:
			if (!ModelFacade4Lobby.IsInited)
			{
				return;
			}
			break;
		case eRedDotScope.Battle:
			if (!ModelFacade4Battle.IsInited)
			{
				return;
			}
			break;
		}
		int result = redDotUnitInfo.CalcuValue(param);
		if (!_redDotUnitNameMap.ContainsKey(redDotUnit))
		{
			return;
		}
		foreach (string item in _redDotUnitNameMap.get_Item(redDotUnit))
		{
			if (_redDotNodeDic.ContainsKey(item))
			{
				if (!redDotUnitInfo.IsMultipy)
				{
					_redDotNodeDic.get_Item(item).ChangeResult(result);
				}
				else
				{
					_redDotNodeDic.get_Item(item).ChangeResult_Mul(result, param);
				}
			}
		}
	}

	public bool IsRedDotUnitActive(eRedDotUnit unit)
	{
		if (_activeUnitMap.TryGetValue(unit, out var value))
		{
			return value;
		}
		return false;
	}

	public void CheckDirtyRedDotUnit(string redDotName)
	{
	}

	private void UpdateUnitActiveStatus(RedDotNode node)
	{
		if (node.IsTail && node.RedDotUnit != eRedDotUnit.NONE)
		{
			bool value = node.HasBindings() || node.HasActiveParent();
			_activeUnitMap.set_Item(node.RedDotUnit, value);
		}
		if (node.Parent != null)
		{
			UpdateUnitActiveStatus(node.Parent);
		}
	}

	private void InitRedDotUnitInfo()
	{
		AddRedDotUnitInfo(eRedDotUnit.NewDecorationNum_Mul, CaculateNewDecorationNum, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.AccountLevelReward, CaculateAccountLevelReward, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.NewMailNum, CaculateNewMailNum);
		AddRedDotUnitInfo(eRedDotUnit.NewShopPage_Mul, CaculateNewShopPageNum);
		AddRedDotUnitInfo(eRedDotUnit.NewFriendChatMsg, CaculateNewFriendChatMsgNum, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.NewItemNum_Mul, CaculateNewItemNum, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.NewRoleNum_Mul, CaculateRoleRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.NewAvatarDecoration_Mul, CaculateAvatarDecorationRedDot);
		AddRedDotUnitInfo(eRedDotUnit.NewAvatarTrailing, CaculateAvatarTrailingRedDot);
		AddRedDotUnitInfo(eRedDotUnit.NewFriend, CaculateFriendRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.FriendApply, CaculateFriendApplyRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.TowerDailyReward, CaculateTowerDailyRewardRedDot);
		AddRedDotUnitInfo(eRedDotUnit.TowerList_Mul, CaculateTowerListRedDot);
		AddRedDotUnitInfo(eRedDotUnit.BDCompendiumRole_Mul, CaculateBDCompengiumRoleRedDot);
		AddRedDotUnitInfo(eRedDotUnit.MainActivity, CaculateMainActivityRedDot);
		AddRedDotUnitInfo(eRedDotUnit.Lottery, CaculateLotteryRedDot);
		AddRedDotUnitInfo(eRedDotUnit.SettingPage_Account, CalculateCustomerServiceRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.SettingSubPage_Privacy, CalculateCustomerServiceRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.CustomerServiceRed, CalculateCustomerServiceRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.PlayerGuestRed, CalculatePlayerGuestRedDot, eRedDotScope.All);
		AddRedDotUnitInfo(eRedDotUnit.NewAnnouncement, CalculateAnnouncementRedDot);
		AddRedDotUnitInfo(eRedDotUnit.SeasonReward, CalculateSeasonReward, eRedDotScope.All);
	}

	public int CaculateNewDecorationNum(int type)
	{
		return ModelFacade4All.GetModel<ModelDecoration>().GetNewDecorationNum(type);
	}

	public bool IsUserDecorationNew()
	{
		return ModelFacade4All.GetModel<ModelDecoration>().GetNewDecorationNum() > 0;
	}

	public int CaculateAccountLevelReward()
	{
		if (!ModelFacade4All.GetModel<ModelPlayer>().IsLevelRewardRedDot())
		{
			return 0;
		}
		return 1;
	}

	public int CaculateNewMailNum()
	{
		if (ModelFacade4Lobby.GetModel<ModelMail>() != null)
		{
			return ModelFacade4Lobby.GetModel<ModelMail>().GetNewMailCount();
		}
		return 0;
	}

	public int CaculateNewShopPageNum(int shopPageId)
	{
		return ModelFacade4Lobby.GetModel<ModelShop>().IsShopPageNew(shopPageId);
	}

	public int CaculateNewFriendChatMsgNum()
	{
		return ModelFacade4All.GetModel<ModelChat>().GetNewFriendMsgCount();
	}

	public int CaculateNewItemNum(int tag)
	{
		return ModelFacade4All.GetModel<ModelItem>().GetNewItemCountByType(tag);
	}

	public int CaculateRoleRedDot(int roleId)
	{
		if (roleId == 0)
		{
			return 0;
		}
		int num = 0;
		if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(roleId, out var role))
		{
			if (role.isNew)
			{
				num++;
			}
			if (ModelFacade4All.GetModel<ModelRole>().IsStrategyUpgradeHasRed(roleId))
			{
				num += 2;
			}
		}
		if (ModelFacade4All.GetModel<ModelSkin>().CheckRoleSkinHasNew(roleId))
		{
			num += 4;
		}
		if (ModelFacade4All.GetModel<ModelSkin>().CheckWeaponSkinHasNew(roleId))
		{
			num += 8;
		}
		return num;
	}

	public int CaculateAvatarDecorationRedDot(int partId)
	{
		ModelAvatarDecoration model = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>();
		if (model == null)
		{
			return 0;
		}
		if (partId == 0)
		{
			if (!model.CheckIsNew())
			{
				return 0;
			}
			return 1;
		}
		if (!model.CheckPartIsNew(partId))
		{
			return 0;
		}
		return 1;
	}

	public int CaculateAvatarTrailingRedDot()
	{
		ModelAvatarDecoration model = ModelFacade4Lobby.GetModel<ModelAvatarDecoration>();
		if (model == null)
		{
			return 0;
		}
		if (!model.CheckTrailingIsNew())
		{
			return 0;
		}
		return 1;
	}

	public int CaculateFriendRedDot()
	{
		int num = 0;
		ModelFriend model = ModelFacade4All.GetModel<ModelFriend>();
		if (model != null && model.CheckFriendSysHasNew(FRIEND_VIEW_TYPE.ViewFriend))
		{
			num++;
		}
		return num;
	}

	public int CaculateFriendApplyRedDot()
	{
		int num = 0;
		ModelFriend model = ModelFacade4All.GetModel<ModelFriend>();
		if (model != null && model.CheckFriendSysHasNew(FRIEND_VIEW_TYPE.ViewApply))
		{
			num++;
		}
		return num;
	}

	public int CaculateTowerDailyRewardRedDot()
	{
		ModelTower model = ModelFacade4Lobby.GetModel<ModelTower>();
		if (model != null)
		{
			if (!model.CanGainDailyReward())
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	public int CaculateTowerListRedDot(int towerId)
	{
		return ModelFacade4Lobby.GetModel<ModelTower>()?.GetTowerListRedDot(towerId) ?? 0;
	}

	public int CaculateBDCompengiumRoleRedDot(int roleId)
	{
		return ModelFacade4Lobby.GetModel<ModelBDComp>()?.GetBDCompRoleRedDot(roleId) ?? 0;
	}

	public int CaculateMainActivityRedDot()
	{
		return ModelFacade4Lobby.GetModel<ModelActivity>()?.GetMainActivityRedDot() ?? 0;
	}

	public int CaculateLotteryRedDot()
	{
		return ModelFacade4Lobby.GetModel<ModelLottery>()?.GetRedDot() ?? 0;
	}

	public int CalculateCustomerServiceRedDot()
	{
		if (!CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.IsCustomerServiceMsg())
		{
			return 0;
		}
		return 1;
	}

	public int CalculatePlayerGuestRedDot()
	{
		if (!CSnap.Core.MonoSingleton<ChannelSDKManager>.Instance.GetIsGuest())
		{
			return 0;
		}
		return 1;
	}

	public int CalculateAnnouncementRedDot()
	{
		return ModelFacade4Lobby.GetModel<ModelAnnouncement>()?.GetRedDotNum() ?? 0;
	}

	public int CalculateSeasonReward()
	{
		ModelBattleSeason model = ModelFacade4All.GetModel<ModelBattleSeason>();
		if (model != null)
		{
			if (!model.HasSeasonReward())
			{
				return 0;
			}
			return 1;
		}
		return 0;
	}

	public void InitRedDotTree()
	{
		mWordList = new List<string>();
		RootNode = new RedDotNode();
		RootNode.Init("Root", null);
		AddWord("MAIN_ACCOUNT", eRedDotType.NORMAL);
		AddWord("MAIN_ACCOUNT/HEAD", eRedDotType.NORMAL);
		AddWord("MAIN_ACCOUNT/HEAD/DECORATION", eRedDotType.NORMAL, eRedDotUnit.NewDecorationNum_Mul);
		AddWord("MAIN_ACCOUNT/LEVEL", eRedDotType.NORMAL, eRedDotUnit.AccountLevelReward);
		AddWord("MAIN_EMAIL", eRedDotType.NUMBER, eRedDotUnit.NewMailNum);
		AddWord("MAIN_CHAT", eRedDotType.NUMBER, eRedDotUnit.NewFriendChatMsg);
		AddWord("MAIN_FRIEND", eRedDotType.NUMBER);
		AddWord("MAIN_SHOP", eRedDotType.NORMAL);
		AddWord("MAIN_SHOP/PAGE", eRedDotType.NORMAL, eRedDotUnit.NewShopPage_Mul);
		AddWord("MAIN_SEASON", eRedDotType.NORMAL, eRedDotUnit.SeasonReward);
		AddWord("MAIN_ROLE", eRedDotType.NORMAL);
		AddWord("MAIN_ROLE/ROLE", eRedDotType.NORMAL);
		AddWord("MAIN_ROLE/ROLE/MUL_ROLE", eRedDotType.NORMAL, eRedDotUnit.NewRoleNum_Mul);
		AddWord("MAIN_ROLE/DECORATION", eRedDotType.NORMAL);
		AddWord("MAIN_ROLE/DECORATION/AVATARDECORATION", eRedDotType.NORMAL);
		AddWord("MAIN_ROLE/DECORATION/AVATARDECORATION/MUL_AVADECOR", eRedDotType.NORMAL, eRedDotUnit.NewAvatarDecoration_Mul);
		AddWord("MAIN_ROLE/DECORATION/AVATARTRAILING", eRedDotType.NORMAL, eRedDotUnit.NewAvatarTrailing);
		AddWord("MAIN_BAG", eRedDotType.NORMAL);
		AddWord("MAIN_BAG/MUL_TAG", eRedDotType.NORMAL, eRedDotUnit.NewItemNum_Mul);
		AddWord("MAIN_FRIEND/MAIN_FRIEND_APPLY", eRedDotType.NORMAL, eRedDotUnit.FriendApply);
		AddWord("MAIN_FRIEND/MAIN_FRIEND_NEWFRIEND", eRedDotType.NORMAL, eRedDotUnit.NewFriend);
		AddWord("MAIN_TOWER", eRedDotType.NORMAL);
		AddWord("MAIN_TOWER/TOWER_TOWERLIST_MUL_TYPE", eRedDotType.NORMAL, eRedDotUnit.TowerList_Mul);
		AddWord("MAIN_BDCOMPENDIUM", eRedDotType.NORMAL);
		AddWord("MAIN_BDCOMPENDIUM/ROLE_MUL", eRedDotType.NORMAL, eRedDotUnit.BDCompendiumRole_Mul);
		AddWord("MAIN_ACTIVITY", eRedDotType.NORMAL, eRedDotUnit.MainActivity);
		AddWord("MAIN_LOTTERY", eRedDotType.NORMAL, eRedDotUnit.Lottery);
		AddWord("MAIN_SETTING", eRedDotType.NORMAL);
		AddWord("MAIN_SETTING/PAGE_ACCOUNT", eRedDotType.NORMAL, eRedDotUnit.SettingPage_Account);
		AddWord("MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT", eRedDotType.NORMAL, eRedDotUnit.SettingSubPage_Privacy);
		AddWord("MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT/CUSTOMER_SERVICE_RED", eRedDotType.NORMAL, eRedDotUnit.CustomerServiceRed);
		AddWord("MAIN_SETTING/PAGE_ACCOUNT/SUB_PAGE_ACCOUNT/PLAYER_GUEST_RED", eRedDotType.NORMAL, eRedDotUnit.PlayerGuestRed);
		AddWord("MAIN_ANNOUNCEMENT", eRedDotType.NORMAL, eRedDotUnit.NewAnnouncement);
	}

	public void AddWord(string word, eRedDotType redDotType = eRedDotType.NONE, eRedDotUnit calcuUnit = eRedDotUnit.NONE)
	{
		string[] collection = word.Split('/');
		mWordList.Clear();
		mWordList.AddRange(collection);
		int count = mWordList.Count;
		RedDotNode redDotNode = RootNode;
		for (int i = 0; i < count; i++)
		{
			string nodeWord = mWordList.get_Item(i);
			bool flag = i == count - 1;
			if (!redDotNode.ContainWord(nodeWord))
			{
				if (flag)
				{
					redDotNode = redDotNode.AddChildNode(nodeWord, flag, redDotType, calcuUnit);
					if (calcuUnit != eRedDotUnit.NONE)
					{
						if (!_redDotUnitNameMap.ContainsKey(calcuUnit))
						{
							_redDotUnitNameMap.Add(calcuUnit, new List<string>());
						}
						_redDotUnitNameMap.get_Item(calcuUnit).Add(word);
					}
					_redDotNodeDic.Add(word, redDotNode);
				}
				else
				{
					redDotNode = redDotNode.AddChildNode(nodeWord, flag);
				}
			}
			else
			{
				redDotNode = redDotNode.GetChildNode(nodeWord);
				redDotNode.IsTail = flag;
				if (flag)
				{
					Debug.Log("添加重复单词:" + word);
				}
			}
		}
	}

	public bool RemoveWord(string word)
	{
		if (string.IsNullOrEmpty(word))
		{
			Debug.LogError("不允许移除空单词!");
			return false;
		}
		RedDotNode wordNode = GetWordNode(word);
		if (wordNode == null)
		{
			Debug.LogError("找不到单词:" + word + "的节点信息，移除单词失败!");
			return false;
		}
		if (wordNode.IsRoot)
		{
			Debug.LogError("不允许删除根节点!");
			return false;
		}
		if (!wordNode.IsTail)
		{
			Debug.LogError("单词:" + word + "的节点不是单词节点，移除单词失败!");
			return false;
		}
		if (wordNode.ChildCount > 0)
		{
			wordNode.IsTail = false;
			return true;
		}
		wordNode.RemoveFromParent();
		RedDotNode parent = wordNode.Parent;
		while (parent != null && !parent.IsRoot)
		{
			if (parent.ChildCount == 0 && !parent.IsTail)
			{
				parent.RemoveFromParent();
			}
			parent = parent.Parent;
			if (parent.ChildCount > 0)
			{
				break;
			}
		}
		return true;
	}

	public RedDotNode GetWordNode(string word)
	{
		if (string.IsNullOrEmpty(word))
		{
			Debug.LogError("无法获取空单词的单次节点!");
			return null;
		}
		string[] array = word.Split('/');
		RedDotNode redDotNode = RootNode;
		string[] array2 = array;
		foreach (string nodeWord in array2)
		{
			RedDotNode childNode = redDotNode.GetChildNode(nodeWord);
			if (childNode == null)
			{
				break;
			}
			redDotNode = childNode;
		}
		if (redDotNode == null || !redDotNode.IsTail)
		{
			Debug.Log("找不到单词:" + word + "的单词节点!");
			return null;
		}
		return redDotNode;
	}

	private bool FindWord(RedDotNode trieNode, List<string> wordList)
	{
		if (wordList.Count == 0)
		{
			return true;
		}
		string nodeWord = wordList.get_Item(0);
		if (!trieNode.ContainWord(nodeWord))
		{
			return false;
		}
		RedDotNode childNode = trieNode.GetChildNode(nodeWord);
		wordList.RemoveAt(0);
		return FindWord(childNode, wordList);
	}

	private bool MatchWord(RedDotNode trieNode, List<string> wordList)
	{
		if (wordList.Count == 0)
		{
			return trieNode.IsTail;
		}
		string nodeWord = wordList.get_Item(0);
		if (!trieNode.ContainWord(nodeWord))
		{
			return false;
		}
		RedDotNode childNode = trieNode.GetChildNode(nodeWord);
		wordList.RemoveAt(0);
		return MatchWord(childNode, wordList);
	}

	public List<string> GetWordList()
	{
		return GetNodeWorldList(RootNode, string.Empty);
	}

	private List<string> GetNodeWorldList(RedDotNode trieNode, string preFix)
	{
		List<string> list = new List<string>();
		foreach (string key in trieNode.ChildNodesMap.Keys)
		{
			RedDotNode redDotNode = trieNode.ChildNodesMap.get_Item(key);
			string text = ((!trieNode.IsRoot) ? $"{preFix}{'/'}{key}" : (preFix + key));
			if (redDotNode.IsTail)
			{
				list.Add(text);
			}
			if (redDotNode.ChildNodesMap.Count > 0)
			{
				List<string> nodeWorldList = GetNodeWorldList(redDotNode, text);
				list.AddRange(nodeWorldList);
			}
		}
		return list;
	}
}
