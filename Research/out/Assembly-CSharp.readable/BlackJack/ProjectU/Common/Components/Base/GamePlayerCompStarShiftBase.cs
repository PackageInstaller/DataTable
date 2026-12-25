using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStarShiftBase : GamePlayerCompBase, IGamePlayerCompStarShiftBase, IGamePlayerComp, IGamePlayerStarShiftBase, IGameEventPipeListener
{
	private IStarShiftDataContainerBase _0024PPb;

	private IGamePlayerCompFuncOpenBase _0024qPb;

	private IGamePlayerCompCharacterBase _0024QPb;

	private IGamePlayerCompEventPipeBase _0024rPb;

	protected GamePlayerCompStarShiftBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "StarShift";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024PPb = _0024NrB()._0024LRd();
		_0024qPb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024QPb = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		_0024rPb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024rPb._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
		if (_0024PPb._0024hJE() && p1.m_eventId == GameEventIdDefine.CharacterLevelUpToLevel)
		{
			_0024zJc(p1 as GameEventDefault);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterLevelUpToLevel };
	}

	private ActorSignCultivateInfo _0024vJc(int p1)
	{
		ActorSignCultivateInfo actorSignCultivateInfo = _0024PPb._0024iJE(p1);
		if (actorSignCultivateInfo == null)
		{
			actorSignCultivateInfo = ActorSignCultivateInfo._0024pMb(p1);
			_0024PPb._0024IJE(actorSignCultivateInfo);
		}
		return actorSignCultivateInfo;
	}

	private void _0024VJc(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_StarShift && !_0024PPb._0024hJE())
		{
			_0024wJc();
			_0024PPb._0024HJE();
		}
	}

	private void _0024wJc()
	{
		foreach (CharacterInfo item in _0024QPb._0024UnD())
		{
			ActorSign actorSign = ActorSign.ActorSign_None;
			if (item.CharacterData != null)
			{
				actorSign = item.CharacterData.ActorSign;
			}
			if (actorSign != ActorSign.ActorSign_None)
			{
				ActorSignCultivateInfo actorSignCultivateInfo = _0024vJc((int)actorSign);
				actorSignCultivateInfo._0024PMb(item.Level);
				int p = 1;
				int num = 0;
				if (item.Weapon != null)
				{
					p = item.Weapon.EnhanceLevel;
					num = item.Weapon.Grade;
				}
				actorSignCultivateInfo._0024qMb(p);
				if (num > 4)
				{
					num = 4;
				}
				actorSignCultivateInfo._0024QMb(num);
				_0024WJc(actorSignCultivateInfo, item.InnerPowerInfo);
				_0024xJc(actorSignCultivateInfo, item.EquipInfos);
				_0024yJc(actorSignCultivateInfo, item.m_listStarInfo.StargazingInfos);
				_0024YJc(actorSignCultivateInfo, item.m_listStarInfo.BigStarStepInfos);
			}
		}
	}

	private void _0024WJc(ActorSignCultivateInfo p1, CharacterInnerPowerInfo p2)
	{
		if (p2 == null)
		{
			return;
		}
		foreach (KeyValuePair<InnerPowerBranch, int> item in p2.Branch2Level)
		{
			p1._0024rMb((int)item.Key, item.Value);
		}
	}

	private void _0024xJc(ActorSignCultivateInfo p1, Dictionary<CharacterEquipType, CharacterEquipInfo> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		foreach (CharacterEquipInfo value in p2.Values)
		{
			p1._0024RMb((int)value.EquipType, value.Section);
		}
	}

	private bool _0024XJc(List<CharacterStargazingStepInfo> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int num = 4;
		if (p1.Count < num)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (!p1.get_Item(i)._0024XGb())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024yJc(ActorSignCultivateInfo p1, List<CharacterStargazingStepInfo> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return;
		}
		int num = 4;
		bool flag = _0024XJc(p2);
		for (int i = 0; i < p2.Count; i++)
		{
			int p3 = p2.get_Item(i).Level;
			if (i < num && !flag)
			{
				p3 = 0;
			}
			p1._0024sMb(i, p3);
		}
	}

	private void _0024YJc(ActorSignCultivateInfo p1, List<CharacterStargazingStepInfo> p2)
	{
		if (p2 != null && p2.Count != 0)
		{
			for (int i = 0; i < p2.Count; i++)
			{
				p1._0024SMb(i, p2.get_Item(i).Level);
			}
		}
	}

	private void _0024zJc(GameEventDefault p1)
	{
		if (p1 != null && p1.m_p4 != 400)
		{
			int p2 = p1.m_p3;
			ActorSignCultivateInfo actorSignCultivateInfo = _0024vJc(p2);
			int p3 = p1.m_p2;
			if (actorSignCultivateInfo._0024PMb(p3))
			{
				_0024rPb._0024StD(new GameEventDefault(GameEventIdDefine.StarShiftCharacterLevelUp, p2, p3, p1.m_p1));
			}
		}
	}
}
