using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStarShiftBase : GamePlayerCompBase, IGamePlayerCompStarShiftBase, IGamePlayerComp, IGamePlayerStarShiftBase, IGameEventPipeListener
{
	private IStarShiftDataContainerBase _0024RMb;

	private IGamePlayerCompFuncOpenBase _0024sMb;

	private IGamePlayerCompCharacterBase _0024SMb;

	private IGamePlayerCompEventPipeBase _0024tMb;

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
		_0024RMb = _0024kPB()._0024Gmd();
		_0024sMb = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024SMb = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		_0024tMb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024tMb._0024ZMD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024RMb._0024iBE() && _1.m_eventId == GameEventIdDefine.CharacterLevelUpToLevel)
		{
			_0024LGc(_1 as GameEventDefault);
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CharacterLevelUpToLevel };
	}

	private ActorSignCultivateInfo _0024HGc(int _1)
	{
		ActorSignCultivateInfo actorSignCultivateInfo = _0024RMb._0024jBE(_1);
		if (actorSignCultivateInfo == null)
		{
			actorSignCultivateInfo = ActorSignCultivateInfo._0024Fmb(_1);
			_0024RMb._0024JBE(actorSignCultivateInfo);
		}
		return actorSignCultivateInfo;
	}

	private void _0024iGc(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_StarShift && !_0024RMb._0024iBE())
		{
			_0024IGc();
			_0024RMb._0024IBE();
		}
	}

	private void _0024IGc()
	{
		foreach (CharacterInfo item in _0024SMb._0024ChD())
		{
			ActorSign actorSign = ActorSign.ActorSign_None;
			if (item.CharacterData != null)
			{
				actorSign = item.CharacterData.ActorSign;
			}
			if (actorSign != ActorSign.ActorSign_None)
			{
				ActorSignCultivateInfo actorSignCultivateInfo = _0024HGc((int)actorSign);
				actorSignCultivateInfo._0024gmb(item.Level);
				int num = 1;
				int num2 = 0;
				if (item.Weapon != null)
				{
					num = item.Weapon.EnhanceLevel;
					num2 = item.Weapon.Grade;
				}
				actorSignCultivateInfo._0024Gmb(num);
				if (num2 > 4)
				{
					num2 = 4;
				}
				actorSignCultivateInfo._0024hmb(num2);
				_0024jGc(actorSignCultivateInfo, item.InnerPowerInfo);
				_0024JGc(actorSignCultivateInfo, item.EquipInfos);
				_0024KGc(actorSignCultivateInfo, item.m_listStarInfo.StargazingInfos);
				_0024lGc(actorSignCultivateInfo, item.m_listStarInfo.BigStarStepInfos);
			}
		}
	}

	private void _0024jGc(ActorSignCultivateInfo _1, CharacterInnerPowerInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (KeyValuePair<InnerPowerBranch, int> item in _1.Branch2Level)
		{
			_1._0024Hmb((int)item.Key, item.Value);
		}
	}

	private void _0024JGc(ActorSignCultivateInfo _1, Dictionary<CharacterEquipType, CharacterEquipInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (CharacterEquipInfo value in _1.Values)
		{
			_1._0024imb((int)value.EquipType, value.Section);
		}
	}

	private bool _0024kGc(List<CharacterStargazingStepInfo> _1)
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
			if (!_1.get_Item(i)._0024pgb())
			{
				return false;
			}
		}
		return true;
	}

	private void _0024KGc(ActorSignCultivateInfo _1, List<CharacterStargazingStepInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		int num = 4;
		bool flag = _0024kGc(_1);
		for (int i = 0; i < _1.Count; i++)
		{
			int num2 = _1.get_Item(i).Level;
			if (i < num && !flag)
			{
				num2 = 0;
			}
			_1._0024Imb(i, num2);
		}
	}

	private void _0024lGc(ActorSignCultivateInfo _1, List<CharacterStargazingStepInfo> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				_1._0024jmb(i, _1.get_Item(i).Level);
			}
		}
	}

	private void _0024LGc(GameEventDefault _1)
	{
		if (_1 != null && _1.m_p4 != 400)
		{
			int p = _1.m_p3;
			ActorSignCultivateInfo actorSignCultivateInfo = _0024HGc(p);
			int p2 = _1.m_p2;
			if (actorSignCultivateInfo._0024gmb(p2))
			{
				_0024tMb._0024AnD(new GameEventDefault(GameEventIdDefine.StarShiftCharacterLevelUp, p, p2, _1.m_p1));
			}
		}
	}
}
