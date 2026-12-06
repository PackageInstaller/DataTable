using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class Talent
{
	private List<TalentNode> _talentPool = new List<TalentNode>();

	private Dictionary<int, TalentNode> _dictRoot = new Dictionary<int, TalentNode>();

	public Buddy OwnerBuddy { get; }

	public Talent(Buddy buddy)
	{
		_talentPool.Clear();
		_dictRoot.Clear();
		OwnerBuddy = buddy;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Talent> dataList);
		if (OwnerBuddy.Data.opposed > 0)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i) != null && dataList.get_Item(i).character == OwnerBuddy.Data.opposed)
				{
					_talentPool.Add(new TalentNode(OwnerBuddy, dataList.get_Item(i)));
				}
			}
		}
		else
		{
			for (int j = 0; j < dataList.Count; j++)
			{
				if (dataList.get_Item(j) != null && dataList.get_Item(j).character == OwnerBuddy.ID)
				{
					_talentPool.Add(new TalentNode(OwnerBuddy, dataList.get_Item(j)));
				}
			}
		}
		BuildTalentGraph();
		for (int k = 0; k < _talentPool.Count; k++)
		{
			if (_talentPool.get_Item(k).Data != null && _talentPool.get_Item(k).Parents.Count == 0)
			{
				int key = _talentPool.get_Item(k).Data.group;
				if (_dictRoot.ContainsKey(key))
				{
					_dictRoot.set_Item(key, _talentPool.get_Item(k));
				}
				else
				{
					_dictRoot.Add(key, _talentPool.get_Item(k));
				}
			}
		}
	}

	public void Dispose()
	{
		_dictRoot.Clear();
		for (int i = 0; i < _talentPool.Count; i++)
		{
			_talentPool.get_Item(i).Dispose();
		}
		_talentPool.Clear();
	}

	public void RefreshTalentProtoData(int[] active)
	{
		if (active == null)
		{
			return;
		}
		for (int i = 0; i < active.Length; i++)
		{
			TalentNode talentNode = GetTalentNode(active[i]);
			if (talentNode != null)
			{
				talentNode.Active = true;
			}
		}
		UpdateTalentPoint();
	}

	public TalentNode GetTalentNode(int id)
	{
		TalentNode result = null;
		for (int i = 0; i < _talentPool.Count; i++)
		{
			if (_talentPool.get_Item(i).Data.ID == id)
			{
				result = _talentPool.get_Item(i);
				break;
			}
		}
		return result;
	}

	public void SetTalentActive(int id, bool active)
	{
		TalentNode talentNode = GetTalentNode(id);
		if (talentNode != null)
		{
			talentNode.Active = active;
			OwnerBuddy.BindChar.SkillSystem.AddAux();
		}
	}

	public List<TalentNode> GetTalentNodes()
	{
		return _talentPool;
	}

	public TalentNode GetRootNode(int group)
	{
		if (_dictRoot.ContainsKey(group))
		{
			return _dictRoot.get_Item(group);
		}
		return null;
	}

	public bool IsTalentActive(int id)
	{
		return GetTalentNode(id)?.Active ?? false;
	}

	public CharacterAttribute GetTalentAttrs()
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		for (int i = 0; i < _talentPool.Count; i++)
		{
			if (_talentPool.get_Item(i).Active)
			{
				characterAttribute.Sum(_talentPool.get_Item(i).Attr);
			}
		}
		return characterAttribute;
	}

	public List<Skill> GetTalentSkills()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < _talentPool.Count; i++)
		{
			if (_talentPool.get_Item(i).Active && _talentPool.get_Item(i).Skill != null)
			{
				list.Add(_talentPool.get_Item(i).Skill);
			}
		}
		return list;
	}

	public void UpdateTalentPoint()
	{
	}

	public int GetActiveCount()
	{
		int num = 0;
		for (int i = 0; i < _talentPool.Count; i++)
		{
			if (_talentPool.get_Item(i).Active)
			{
				num++;
			}
		}
		return num;
	}

	public void UpdateTalent(List<int> talents, Action success, Action fail)
	{
		if (OwnerBuddy == null)
		{
			return;
		}
		string url = Proto_Buddy_SetTalent.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Buddy_SetTalent proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA);
				TalentNode node = null;
				for (int i = 0; i < _talentPool.Count; i++)
				{
					if (talents.Contains(_talentPool.get_Item(i).Data.ID))
					{
						_talentPool.get_Item(i).Active = true;
						node = _talentPool.get_Item(i);
					}
				}
				UpdateTalentPoint();
				OwnerBuddy.BindChar.SkillSystem.AddAux();
				Singleton<RedManager>.Get().UpdateAllCharacterTalentRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_TalentRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Player__BuddyUpgrade>()?.Invoke(OwnerBuddy);
				SSReport.TalentUpgrade(OwnerBuddy.ID, OwnerBuddy.BindChar.Name, node, proto.DATA);
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, OwnerBuddy.ID, talents);
	}

	public void ResetTalent(int charId, Action success, Action fail)
	{
		string url = Proto_Buddy_ResetTalent.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Buddy_ResetTalent proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < _talentPool.Count; i++)
				{
					_talentPool.get_Item(i).Active = false;
				}
				OwnerBuddy.BindChar.SkillSystem.AddAux();
				Singleton<RedManager>.Get().UpdateAllCharacterTalentRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_TalentRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Player__BuddyUpgrade>()?.Invoke(OwnerBuddy);
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, charId);
	}

	private void BuildTalentGraph()
	{
		for (int i = 0; i < _talentPool.Count; i++)
		{
			TalentNode talentNode = _talentPool.get_Item(i);
			if (talentNode == null)
			{
				continue;
			}
			string[] array = talentNode.Data.parent.Split('|');
			for (int j = 0; j < array.Length; j++)
			{
				if (!string.IsNullOrEmpty(array[j]))
				{
					TalentNode talentNode2 = GetTalentNode(Convert.ToInt32(array[j]));
					if (talentNode2 != null)
					{
						talentNode.AttachParent(talentNode2);
						talentNode2.AttachChildren(talentNode);
					}
				}
			}
		}
	}
}
