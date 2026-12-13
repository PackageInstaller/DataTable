using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStarShiftBase : GamePlayerCompBase, IGamePlayerCompStarShiftBase, IGamePlayerComp, IGamePlayerStarShiftBase, IGameEventPipeListener
{
	private IStarShiftDataContainerBase _0024spb;

	private IGamePlayerCompFuncOpenBase _0024Spb;

	private IGamePlayerCompCharacterBase _0024tpb;

	private IGamePlayerCompEventPipeBase _0024Tpb;

	protected GamePlayerCompStarShiftBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024spb = _0024fQB()._0024JQd();
		_0024Spb = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024tpb = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		_0024Tpb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Tpb._0024PsD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024spb._0024QiE() && _1.m_eventId == GameEventIdDefine.CharacterLevelUpToLevel)
		{
			_0024ljc(_1 as GameEventDefault);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterLevelUpToLevel };
	}

	private ActorSignCultivateInfo _0024hjc(int _1)
	{
		ActorSignCultivateInfo actorSignCultivateInfo = _0024spb._0024RiE(_1);
		if (actorSignCultivateInfo == null)
		{
			actorSignCultivateInfo = ActorSignCultivateInfo._0024jmb(_1);
			_0024spb._0024siE(actorSignCultivateInfo);
		}
		return actorSignCultivateInfo;
	}

	private void _0024Hjc(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_StarShift && !_0024spb._0024QiE())
		{
			_0024ijc();
			_0024spb._0024riE();
		}
	}

	private void _0024ijc()
	{
		foreach (CharacterInfo item in _0024tpb._0024SmD())
		{
			ActorSign actorSign = ActorSign.ActorSign_None;
			if (item.CharacterData != null)
			{
				actorSign = item.CharacterData.ActorSign;
			}
			if (actorSign != ActorSign.ActorSign_None)
			{
				ActorSignCultivateInfo actorSignCultivateInfo = _0024hjc((int)actorSign);
				actorSignCultivateInfo._0024Jmb(item.Level);
				int num = 1;
				int num2 = 0;
				if (item.Weapon != null)
				{
					num = item.Weapon.EnhanceLevel;
					num2 = item.Weapon.Grade;
				}
				actorSignCultivateInfo._0024kmb(num);
				if (num2 > 4)
				{
					num2 = 4;
				}
				actorSignCultivateInfo._0024Kmb(num2);
				_0024Ijc(actorSignCultivateInfo, item.InnerPowerInfo);
				_0024jjc(actorSignCultivateInfo, item.EquipInfos);
				_0024kjc(actorSignCultivateInfo, item.m_listStarInfo.StargazingInfos);
				_0024Kjc(actorSignCultivateInfo, item.m_listStarInfo.BigStarStepInfos);
			}
		}
	}

	private void _0024Ijc(ActorSignCultivateInfo _1, CharacterInnerPowerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<InnerPowerBranch, int> item in _1.Branch2Level)
		{
			_1._0024lmb((int)item.Key, item.Value);
		}
	}

	private void _0024jjc(ActorSignCultivateInfo _1, Dictionary<CharacterEquipType, CharacterEquipInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (CharacterEquipInfo value in _1.Values)
		{
			_1._0024Lmb((int)value.EquipType, value.Section);
		}
	}

	private bool _0024Jjc(List<CharacterStargazingStepInfo> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = 4;
		if (_1.Count < num)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (!_1.get_Item(i)._0024Rgb())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024kjc(ActorSignCultivateInfo _1, List<CharacterStargazingStepInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		int num = 4;
		bool flag = _0024Jjc(_1);
		for (int i = 0; i < _1.Count; i++)
		{
			int num2 = _1.get_Item(i).Level;
			if (i < num && !flag)
			{
				num2 = 0;
			}
			_1._0024mmb(i, num2);
		}
	}

	private void _0024Kjc(ActorSignCultivateInfo _1, List<CharacterStargazingStepInfo> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				_1._0024Mmb(i, _1.get_Item(i).Level);
			}
		}
	}

	private void _0024ljc(GameEventDefault _1)
	{
		if (_1 != null && _1.m_p4 != 400)
		{
			int p = _1.m_p3;
			ActorSignCultivateInfo actorSignCultivateInfo = _0024hjc(p);
			int p2 = _1.m_p2;
			if (actorSignCultivateInfo._0024Jmb(p2))
			{
				_0024Tpb._0024QsD(new GameEventDefault(GameEventIdDefine.StarShiftCharacterLevelUp, p, p2, _1.m_p1));
			}
		}
	}
}
