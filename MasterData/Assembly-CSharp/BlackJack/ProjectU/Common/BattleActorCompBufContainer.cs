using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompBufContainer(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompBufContainer, IBattleActorComp, ICommonActorComp, IBattleActorBufContainer, ICommonActorCompBufContainer, IPropertiesProvider
{
	private static readonly List<BufFuncType> _0024ll = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_RankUpBuf2OtherBufImm,
		BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf
	};

	private IBattleActorCompEventPipe _0024Ll;

	protected ICommonActorCompBasic m_compBasicCommon;

	private List<IBufProvider> _0024ml = new List<IBufProvider>();

	protected List<ActorBufBase> m_bufList = new List<ActorBufBase>();

	private int _0024Ml;

	private bool _0024nl = true;

	private readonly List<ActorBufBase> _0024Nl = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufListAsSrcActor = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufSignChanges = new List<ActorBufBase>();

	private int _0024ol;

	protected List<ActorBufBase> m_detachBufList = new List<ActorBufBase>();

	private List<KeyValuePair<ActorBufBase, bool>> _0024Ol;

	[CompilerGenerated]
	private Action<int> _0024pl;

	private int _0024Pl;

	private bool _0024ql;

	private bool _0024Ql;

	private bool _0024rl;

	private bool _0024Rl;

	private bool _0024sl;

	private bool _0024Sl;

	private readonly ListPool<ActorBufBase> _0024tl = new ListPool<ActorBufBase>();

	protected List<ActorBufBase> m_bufAreaApplys = new List<ActorBufBase>();

	private bool _0024Tl;

	protected List<ActorBufBase> m_bufAuras = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufAuraApplys = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufZocs = new List<ActorBufBase>();

	private List<ActorBufBase> _0024ul = new List<ActorBufBase>();

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public event Action<int> EventOnPropertiesGroupDirty
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024pl;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024pl;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		OwnerChar._0024UNC()._0024zJC(this);
		_0024Ll = OwnerChar._0024TNC();
		m_compBasicCommon = OwnerChar._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024sl = true;
		return true;
	}

	public ActorBufBase _0024QBC(int _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024wK() == _1)
			{
				return buf;
			}
		}
		return null;
	}

	public ActorBufBase _0024rBC(int _1, BattleActorChar _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024wK() == _1 && _1 == buf._0024bl())
			{
				return buf;
			}
		}
		return null;
	}

	public ActorBufBase _0024TBC(int _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024WK() == _1)
			{
				return buf;
			}
		}
		return null;
	}

	private List<ActorBufBase> _0024olC()
	{
		return m_bufList;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024uBC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $olC
		return this._0024olC();
	}

	private List<ActorBufBase> _0024OlC()
	{
		return _0024Nl;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024UBC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OlC
		return this._0024OlC();
	}

	public List<ActorBufBase> _0024vBC()
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((buf._0024kl() || buf._0024Ol()) && buf._0024zK() == null)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	private IEnumerable<ActorBufBase> _0024plC()
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024YK())
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024VBC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $plC
		return this._0024plC();
	}

	public void _0024XBC(BufFuncType _1, bool _1 = false)
	{
		List<ActorBufTriggerable> list = _0024sW<ActorBufTriggerable>(_1);
		if (_1 && list.Count > 1)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				ActorBufTriggerable actorBufTriggerable = list.get_Item(num);
				if (actorBufTriggerable == null || !actorBufTriggerable._0024ViC())
				{
					list.RemoveAt(num);
				}
			}
		}
		foreach (ActorBufTriggerable item in list)
		{
			item?._0024WFC();
		}
	}

	private List<ActorBufBase> _0024PlC(BufFuncType _1)
	{
		return _0024sW<ActorBufBase>(_1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024wBC(BufFuncType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PlC
		return this._0024PlC(_1);
	}

	public List<T> _0024wBC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return _0024sW<T>(_1);
	}

	public IEnumerable<T> _0024WBC<T>(BufFuncType _1) where T : ActorBufBase
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024VK() == _1)
			{
				yield return buf as T;
			}
		}
	}

	public bool _0024qlC()
	{
		return _0024ol > 0;
	}

	public int _0024xBC()
	{
		using (IEnumerator<ActorBufAttachBufBySuccessiveSkillAfterCastSkill> enumerator = _0024WBC<ActorBufAttachBufBySuccessiveSkillAfterCastSkill>(BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current._0024qk();
			}
		}
		return 0;
	}

	private List<T> _0024sW<T>(BufFuncType _1) where T : ActorBufBase
	{
		List<T> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024VK() == _1)
			{
				if (list == null)
				{
					list = new List<T>();
				}
				if (buf is T item)
				{
					list.Add(item);
				}
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs<T>.EmptyBufLst;
		}
		return list;
	}

	private List<ActorBufBase> _0024QlC(List<BufFuncType> _1)
	{
		return _0024SW(_1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024yBC(List<BufFuncType> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QlC
		return this._0024QlC(_1);
	}

	private IEnumerable<ActorBufBase> _0024rlC(List<BufFuncType> _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1.ContainsForBufFuncType(buf._0024VK()))
			{
				yield return buf;
			}
		}
	}

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024YBC(List<BufFuncType> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rlC
		return this._0024rlC(_1);
	}

	private List<ActorBufBase> _0024SW(List<BufFuncType> _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1.ContainsForBufFuncType(buf._0024VK()))
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	private IEnumerable<ActorBufBase> _0024RlC(BufCategory _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(_1))
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024zBC(BufCategory _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RlC
		return this._0024RlC(_1);
	}

	public IEnumerable<ActorBufBase> _0024acC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		return _0024tW(_1, _1, _1);
	}

	public bool _0024EcC()
	{
		return m_bufSignChanges.Count > 0;
	}

	public List<ActorBufBase> _0024fcC()
	{
		return m_bufSignChanges;
	}

	private List<ActorBufBase> _0024tW(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(_1, _1, _1))
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	private List<ActorBufBase> _0024slC(int _1, List<ActorBufBase> _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((1 << (int)buf.Config.ActiveBattleStageType) & _1) == 0)
			{
				continue;
			}
			if (list == null)
			{
				if (_1 == null)
				{
					list = new List<ActorBufBase>();
				}
				else
				{
					_1.Clear();
					list = _1;
				}
			}
			list.Add(buf);
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024ZBC(int _1, List<ActorBufBase> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $slC
		return this._0024slC(_1, _1);
	}

	private List<ActorBufBase> _0024TW(Predicate<ActorBufBase> _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1(buf))
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	private bool _0024SlC(FightLogicFlag _1, bool _1)
	{
		return _0024uW(_1, _1);
	}

	bool IBattleActorBufContainer._0024FcC(FightLogicFlag _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SlC
		return this._0024SlC(_1, _1);
	}

	protected bool _0024uW(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(_1, _1, _1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024gcC(bool _1, bool _1 = true)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024vl(_1, _1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024GcC(FightLogicFlag _1, List<int> _1, bool _1 = true)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Vl(_1, _1, _1))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024hcC(BufDetachPeriod _1)
	{
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.DetachPeriod == _1)
			{
				if (listUsePool == null)
				{
					listUsePool = _0024Nx();
				}
				listUsePool.Add(buf);
			}
		}
		if (listUsePool == null)
		{
			return;
		}
		foreach (ActorBufBase item in listUsePool)
		{
			if (item.CanDetachSelf)
			{
				_0024fx(item);
			}
		}
		listUsePool._0024Hf();
	}

	private bool _0024tlC(int _1, int _1, bool _1, bool _1)
	{
		int num = 0;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_1);
		if (configDataBufCategorySetInfo == null)
		{
			return false;
		}
		foreach (ActorBufBase buf in m_bufList)
		{
			if (!_1 || buf.Config.Visible != BuffShowType.BuffShowType_Hide)
			{
				if (buf.Config.ContainsBufCategorySet(_1, configDataBufCategorySetInfo) && (!_1 || buf._0024CgC()))
				{
					num++;
				}
				if (num >= _1)
				{
					return true;
				}
			}
		}
		return false;
	}

	bool IBattleActorBufContainer._0024HcC(int _1, int _1, bool _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tlC
		return this._0024tlC(_1, _1, _1, _1);
	}

	public int _0024icC(int _1, bool _1 = false)
	{
		int num = 0;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_1);
		if (configDataBufCategorySetInfo == null)
		{
			return num;
		}
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1 && buf.Config.Visible == BuffShowType.BuffShowType_Hide)
			{
				continue;
			}
			foreach (BufCategory category in buf.Config.Categories)
			{
				if (configDataBufCategorySetInfo.Categories.ContainsForBufCategory(category))
				{
					num++;
					break;
				}
			}
		}
		return num;
	}

	public ActorBufExtraMove _0024IcC()
	{
		if (!(m_owner is IBattleActorCharCompOwner battleActorCharCompOwner))
		{
			return null;
		}
		int num = 0;
		ActorBufExtraMove result = null;
		foreach (ActorBufExtraMove item in _0024sW<ActorBufExtraMove>(BufFuncType.BufFuncType_ExtraMove))
		{
			if (!item._0024ViC())
			{
				continue;
			}
			if (item.Config.FuncParams.get_Item(0) == -1)
			{
				int num2 = battleActorCharCompOwner._0024pNC()._0024dEC();
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -2)
			{
				int num3 = battleActorCharCompOwner._0024pNC()._0024hlC();
				if (num3 > num)
				{
					num = num3;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -3)
			{
				int num4 = battleActorCharCompOwner._0024pNC()._0024GEC() * 1000;
				if (num4 > num)
				{
					num = num4;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) > num)
			{
				num = item.Config.FuncParams.get_Item(0);
				result = item;
			}
		}
		return result;
	}

	public void _0024jcC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo != null)
		{
			_0024vW(configDataActorBufInfo, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1);
			return;
		}
		DebugUtility._0024Pdb("BufId conf error bufId：{0}", _1);
	}

	private bool _0024UW(int _1, int _1)
	{
		if (_1 < 0 && _1 >= 0)
		{
			return true;
		}
		if (_1 < 0)
		{
			return false;
		}
		return _1 >= _1;
	}

	private void _0024vW(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		_0024VW(_1, _1, _1, _1, _1, _1, _1, _1);
		if (_1.FuncType == BufFuncType.BufFuncType_Batch)
		{
			_0024Bx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_BatchRandom)
		{
			_0024cx(_1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			_0024Cx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Aura)
		{
			_0024dx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Zoc)
		{
			_0024Dx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_GodDemonBatch)
		{
			_0024ex(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else
		{
			_0024XW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	private void _0024VW(ConfigDataActorBufInfo _1, int _1, int _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1)
	{
		BattleActorChar battleActorChar = null;
		if (_1 != null)
		{
			battleActorChar = _1;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024boC() as BattleActorChar;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024boC() as BattleActorChar;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024al();
		}
		if (battleActorChar == null)
		{
			return;
		}
		foreach (ActorBufBase item in battleActorChar._0024wBC(BufFuncType.BufFuncType_ProvideExtraBufWhenAttachBuf))
		{
			int num = 0;
			ActorBufProvideExtraBufWhenAttachBuf actorBufProvideExtraBufWhenAttachBuf = item as ActorBufProvideExtraBufWhenAttachBuf;
			if (actorBufProvideExtraBufWhenAttachBuf != null && actorBufProvideExtraBufWhenAttachBuf._0024CgC())
			{
				int num2 = actorBufProvideExtraBufWhenAttachBuf._0024SQ();
				if (num2 != -1)
				{
					ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num2);
					if (_1.IsSubsetOfCategory(configDataBufCategorySetInfo.Categories) && _0024icC(num2) > 0)
					{
						num = actorBufProvideExtraBufWhenAttachBuf._0024sQ();
					}
				}
				else
				{
					num = actorBufProvideExtraBufWhenAttachBuf._0024sQ();
				}
			}
			if (num != 0)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
				_0024XW(configDataActorBufInfo, _1, _1, BufSrcType.BuffApply, null, null, null, actorBufProvideExtraBufWhenAttachBuf, _1: false, null, _1: false, _1);
				actorBufProvideExtraBufWhenAttachBuf._0024WFC();
			}
		}
	}

	public int _0024wW(ConfigDataActorBufInfo _1, BattleActorChar _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe item in _1._0024WBC<ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe>(BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe))
		{
			if (item._0024CgC() && _1.Categories.ContainsForBufCategory((BufCategory)item._0024jJ()))
			{
				num += item._0024JJ();
			}
		}
		return num;
	}

	private static bool _0024WW(ActorBufBase _1, List<BufFuncType> _1)
	{
		if (_1 != null && _1.ContainsForBufFuncType(_1._0024VK()))
		{
			return true;
		}
		return false;
	}

	private bool _0024xW(ActorBufBase _1)
	{
		if (_1 != null && _1._0024al() != m_owner)
		{
			return false;
		}
		return _0024WW(_1, _0024ll);
	}

	private ActorBufBase _0024XW(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		int iD = _1.ID;
		bool flag = true;
		int num = _1;
		ReplaceRule replaceRule = _1.ReplaceRule;
		ActorBufBase actorBufBase = null;
		PropertiesCache propertiesCache = null;
		if (_0024bCC(_1))
		{
			return null;
		}
		if (!_0024xW(_1))
		{
			foreach (BufCategory category in _1.Categories)
			{
				if (_0024zW(category))
				{
					if (_1 != BufSrcType.AuraApply && _1 != BufSrcType.AreaApply && _1 != BufSrcType.FacilityApply)
					{
						m_env._0024iab(m_owner as BattleActorBase, ProcessImmuneType.Buf);
					}
					return null;
				}
			}
		}
		if (_1.FuncType == BufFuncType.BufFuncType_CreateAreaBySelfLocation)
		{
			if (_0024Tl)
			{
				return null;
			}
			_0024ox();
		}
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Priority:
		{
			int num3 = ((_1 > 0) ? _1 : _1.LifeTime);
			num3 += _0024wW(_1, _1);
			foreach (ActorBufBase buf in m_bufList)
			{
				if (buf.Config.SubType == _1.SubType)
				{
					if (_1.Priority > buf.Config.Priority)
					{
						actorBufBase = buf;
						break;
					}
					if (_1.Priority == buf.Config.Priority && _0024UW(num3, buf._0024Fl()))
					{
						actorBufBase = buf;
						break;
					}
					flag = false;
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_Refresh:
			actorBufBase = _0024QBC(iD);
			break;
		case ReplaceRule.ReplaceRule_Ignore:
			if (_0024QBC(iD) != null)
			{
				flag = false;
			}
			break;
		case ReplaceRule.ReplaceRule_Overlap:
		{
			ActorBufBase actorBufBase5 = null;
			int num4 = 0;
			foreach (ActorBufBase buf2 in m_bufList)
			{
				if (buf2._0024wK() == iD)
				{
					num4++;
					if (actorBufBase5 == null)
					{
						actorBufBase5 = buf2;
					}
					else if (actorBufBase5._0024Fl() > buf2._0024Fl())
					{
						actorBufBase5 = buf2;
					}
				}
			}
			if (num4 >= _1.OverlapMax)
			{
				actorBufBase = actorBufBase5;
			}
			break;
		}
		case ReplaceRule.ReplaceRule_OverlapBySrc:
		{
			ActorBufBase actorBufBase6 = null;
			int num5 = 0;
			foreach (ActorBufBase buf3 in m_bufList)
			{
				if (buf3._0024wK() != iD)
				{
					continue;
				}
				if (buf3._0024bl() == _1)
				{
					actorBufBase = buf3;
					continue;
				}
				num5++;
				if (actorBufBase6 == null)
				{
					actorBufBase6 = buf3;
				}
				else if (actorBufBase6._0024Fl() > buf3._0024Fl())
				{
					actorBufBase6 = buf3;
				}
			}
			if (num5 >= _1.OverlapMax)
			{
				actorBufBase = actorBufBase6;
			}
			break;
		}
		case ReplaceRule.ReplaceRule_Accumulate:
		{
			ActorBufBase actorBufBase3 = _0024QBC(iD);
			if (actorBufBase3 != null && actorBufBase3._0024xK() <= actorBufBase3.Config.LevelMax)
			{
				actorBufBase = actorBufBase3;
				num += actorBufBase3._0024xK();
				if (num > actorBufBase3.Config.LevelMax)
				{
					num = actorBufBase3.Config.LevelMax;
				}
				_1 = actorBufBase3.SrcType;
				if (actorBufBase3._0024cgC())
				{
					propertiesCache = new PropertiesCache(actorBufBase3._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_AccumulateBySource:
		{
			ActorBufBase actorBufBase4 = _0024rBC(iD, _1);
			if (actorBufBase4 != null && actorBufBase4._0024xK() <= actorBufBase4.Config.LevelMax)
			{
				actorBufBase = actorBufBase4;
				num += actorBufBase4._0024xK();
				if (num > actorBufBase4.Config.LevelMax)
				{
					num = actorBufBase4.Config.LevelMax;
				}
				if (actorBufBase4._0024cgC())
				{
					propertiesCache = new PropertiesCache(actorBufBase4._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_TimeRemain:
		{
			int num2 = ((_1 > 0) ? _1 : _1.LifeTime);
			num2 += _0024wW(_1, _1);
			foreach (ActorBufBase buf4 in m_bufList)
			{
				if (buf4.Config.SubType == _1.SubType)
				{
					if (_0024UW(num2, buf4._0024Fl()))
					{
						actorBufBase = buf4;
						break;
					}
					flag = false;
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_TeammateAccumulate:
		{
			if (!_1)
			{
				_0024Mx(iD, num);
			}
			num = _0024mx(iD);
			if (num > _1.LevelMax)
			{
				num = _1.LevelMax;
			}
			ActorBufBase actorBufBase2 = _0024QBC(iD);
			if (actorBufBase2 != null && actorBufBase2._0024xK() <= actorBufBase2.Config.LevelMax)
			{
				actorBufBase = actorBufBase2;
				_1 = actorBufBase2.SrcType;
				if (actorBufBase2._0024cgC())
				{
					propertiesCache = new PropertiesCache(actorBufBase2._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_AccumulateTimeMax:
		{
			int val = ((_1 > 0) ? _1 : _1.LifeTime);
			foreach (ActorBufBase buf5 in m_bufList)
			{
				if (buf5.Config.SubType == _1.SubType)
				{
					actorBufBase = buf5;
					num += buf5._0024xK();
					_1 = Math.Max(val, buf5._0024Fl());
					break;
				}
			}
			break;
		}
		}
		if (actorBufBase != null)
		{
			_0024fx(actorBufBase, _1: true);
		}
		_0024sl = true;
		if (flag)
		{
			ActorBufBase actorBufBase7 = _0024ZW(iD, num, _1, _1, _1, _1, _1, _1, propertiesCache);
			if (actorBufBase7 != null)
			{
				if (_1 == null && m_env._0024gzC() == m_owner && _1 != BufSrcType.EventApplyNoExtraLifeTime)
				{
					actorBufBase7._0024jl();
				}
				else if (_1 != null && _1.m_hasExtraLifeTime)
				{
					actorBufBase7._0024jl();
				}
				actorBufBase7._0024zl(_1);
				bool flag2 = false;
				if (_1 != null)
				{
					flag2 = _1.Config.IsBatchAttachBuf == 1;
				}
				m_env._0024Iab(m_owner as BattleActorBase, actorBufBase7, 0, 0, flag2, _1);
				actorBufBase7._0024mFC(m_owner as BattleActorChar);
				actorBufBase7._0024ggC(m_owner as BattleActorChar);
				if (_0024pl != null)
				{
					_0024pl(0);
				}
				BattleActorChar battleActorChar = m_owner as BattleActorChar;
				_0024yW(battleActorChar, actorBufBase7);
				_0024YW(battleActorChar, actorBufBase7);
				LogicEventBufAttach logicEventBufAttach = new LogicEventBufAttach(actorBufBase7);
				_0024Ll._0024wbC(logicEventBufAttach);
				BattleEventBufAttach battleEventBufAttach = new BattleEventBufAttach(actorBufBase7._0024al()._0024EbC(), actorBufBase7._0024wK(), actorBufBase7._0024xK(), _1);
				m_env._0024pAd(battleEventBufAttach);
				if (battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer && iD == 741086019)
				{
					string text = battleTeamPlayer._0024IIA();
					DebugUtility._0024Odb("AttachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}, attach level:{4}, level:{5}", battleActorChar._0024EbC(), iD, battleActorChar._0024WbC(), text, _1, actorBufBase7._0024xK());
				}
				return actorBufBase7;
			}
		}
		return null;
	}

	public void _0024yW(BattleActorChar _1, ActorBufBase _1)
	{
		if (_1._0024sgC() && _1 != null)
		{
			if (_1._0024vAC())
			{
				m_env._0024pab(_1, _1._0024dBC(), _1.GetCurrHp());
			}
			_1._0024FEC();
		}
	}

	private void _0024YW(BattleActorChar _1, ActorBufBase _1)
	{
		if (m_compMap._0024NZc() != BattleFogVisualFieldRuleType.FixByCareerType)
		{
			if (_1._0024aL())
			{
				_1._0024VI(null, null);
			}
			if ((_1.Config.CanChangeFogVisualField || _1.Config.FuncType == BufFuncType.BufFuncType_ExtraFogVisualFieldRange) && m_compMap._0024NZc() == BattleFogVisualFieldRuleType.ModifyByBuf)
			{
				_1._0024VI(null, null);
			}
		}
	}

	private bool _0024zW(BufCategory _1)
	{
		foreach (ActorBufImmune item in _0024sW<ActorBufImmune>(BufFuncType.BufFuncType_Immune))
		{
			if (!item._0024CgC())
			{
				continue;
			}
			for (int i = 0; i < item.Config.FuncParams.Count; i++)
			{
				if (ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(item.Config.FuncParams.get_Item(i)).Categories.ContainsForBufCategory(_1))
				{
					return true;
				}
			}
		}
		return false;
	}

	private ActorBufBase _0024ZW(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, PropertiesCache _1)
	{
		ActorBufBase actorBufBase = ActorBufFactory._0024YO(_0024iLC(), _1, _1, _1, _1, _1, _1, _1, _1);
		if (actorBufBase != null)
		{
			if (!actorBufBase._0024sgC())
			{
				if (_1 != null)
				{
					if (_1._0024boC() != m_owner)
					{
						actorBufBase._0024wl(_1._0024VCA());
						if (_1._0024boC() != null)
						{
							PropertiesCache propertiesCache = new PropertiesCache(((IBattleActorCompOwner)_1._0024boC())._0024UNC());
							actorBufBase._0024Xl(propertiesCache, _1);
						}
					}
				}
				else
				{
					bool flag = false;
					if (_1 != null)
					{
						PropertiesCache propertiesCache2 = _1._0024xl();
						if (propertiesCache2 != null)
						{
							actorBufBase._0024wl(propertiesCache2);
							flag = true;
							if (_1._0024al() != null)
							{
								PropertiesCache propertiesCache3 = new PropertiesCache(((IBattleActorCompOwner)_1._0024al())._0024UNC());
								actorBufBase._0024Xl(propertiesCache3, _1);
							}
						}
					}
					if (!flag && _1 != null && _1 != m_owner)
					{
						PropertiesCache propertiesCache4 = new PropertiesCache(((IBattleActorCompOwner)_1)._0024UNC());
						actorBufBase._0024wl(propertiesCache4);
						actorBufBase._0024Xl(propertiesCache4, _1);
					}
				}
			}
			_0024ax(actorBufBase);
		}
		else
		{
			DebugUtility._0024Pdb("ActorBufFactory.CreateActorBuf fail bufId:{0}", _1);
		}
		return actorBufBase;
	}

	private void _0024ax(ActorBufBase _1)
	{
		m_bufList.Add(_1);
		_0024nl = true;
		if (_0024bx(_1._0024VK()))
		{
			_0024Nl.Add(_1);
		}
		if (_1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			m_bufAuras.Add(_1);
		}
		else if (_1.SrcType == BufSrcType.AuraApply)
		{
			m_bufAuraApplys.Add(_1);
		}
		if (_1.SrcType == BufSrcType.AreaApply)
		{
			m_bufAreaApplys.Add(_1);
		}
		if (_1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			m_bufZocs.Add(_1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_SignChange)
		{
			m_bufSignChanges.Clear();
			m_bufSignChanges.Add(_1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_MirrorSkill)
		{
			_0024ol++;
		}
	}

	private void _0024Ax(ActorBufBase _1)
	{
		m_bufList.Remove(_1);
		_0024nl = true;
		if (_0024bx(_1._0024VK()))
		{
			_0024Nl.Remove(_1);
		}
		_0024sl = true;
		if (_1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			m_bufAuras.Remove(_1);
		}
		else if (_1.SrcType == BufSrcType.AuraApply)
		{
			m_bufAuraApplys.Remove(_1);
		}
		if (_1.SrcType == BufSrcType.AreaApply)
		{
			m_bufAreaApplys.Remove(_1);
		}
		if (_1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			m_bufZocs.Remove(_1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_SignChange)
		{
			m_bufSignChanges.Remove(_1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_MirrorSkill)
		{
			_0024ol--;
		}
	}

	private static bool _0024bx(BufFuncType _1)
	{
		if (_1 != BufFuncType.BufFuncType_NoSensation)
		{
			return _1 == BufFuncType.BufFuncType_NoSensationCategorySet;
		}
		return true;
	}

	private void _0024Bx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		foreach (int funcParam in _1.FuncParams)
		{
			if (funcParam == _1.ID)
			{
				DebugUtility._0024Pdb("AttachBufBatch budId:{0} child buf:{1} is same", _1.ID, funcParam);
			}
			else if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(funcParam) != null)
			{
				_0024jcC(funcParam, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
			}
			else
			{
				DebugUtility._0024Pdb("AttachBufBatch budId:{0} child buf:{1} is null", _1.ID, funcParam);
			}
		}
	}

	private void _0024cx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1)
	{
		ConfigDataBufRandomGroupInfo randomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_1.FuncParams.get_Item(0));
		if (randomGroupInfo == null)
		{
			DebugUtility._0024Pdb("randomGroupInfo is null budId:{0} confBuf.FuncParams[0]:{1}", _1.ID, _1.FuncParams.get_Item(0));
			return;
		}
		int num = _1.FuncParams.get_Item(1);
		num = ((num > 0) ? num : int.MaxValue);
		int count = randomGroupInfo.BufRandomItemList.Count;
		List<int> list = new List<int>();
		if (num >= count)
		{
			foreach (BufRandomItem bufRandomItem in randomGroupInfo.BufRandomItemList)
			{
				list.Add(bufRandomItem.Id);
			}
		}
		else
		{
			List<int> list2 = new List<int>(num);
			SelectByWeight._0024uf((int num3) => (randomGroupInfo.BufRandomItemList.Count > num3) ? randomGroupInfo.BufRandomItemList.get_Item(num3).Value : (-1), num, (int num3) => m_owner._0024tNC()._0024NAd(num3), list2);
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				list.Add(randomGroupInfo.BufRandomItemList.get_Item(list2.get_Item(num2)).Id);
			}
		}
		foreach (int item in list)
		{
			_0024jcC(item, _1, _1, _1, _1, _1, _1, _1, _1: false, null, _1);
		}
	}

	private void _0024Cx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		ActorBufPack actorBufPack = _0024QBC(_1.ID) as ActorBufPack;
		ActorBufPack actorBufPack2 = _0024XW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) as ActorBufPack;
		if (actorBufPack != null && actorBufPack2 != null && actorBufPack != actorBufPack2 && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_OverlapBySrc && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_Overlap)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (m_bufList.Contains(item) && !_0024Fx(item, _1: true))
				{
					_0024Lx(item, _1: true);
					_0024gx(item, _1: true);
				}
			}
		}
		if (actorBufPack2 == null)
		{
			return;
		}
		foreach (int item2 in actorBufPack2._0024OP())
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(item2);
			if (configDataActorBufInfo != null)
			{
				ActorBufBase actorBufBase = _0024XW(configDataActorBufInfo, Math.Min(actorBufPack2._0024xK(), configDataActorBufInfo.LevelMax), _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1);
				if (actorBufBase != null)
				{
					actorBufPack2._0024oP(actorBufBase);
				}
			}
			else
			{
				DebugUtility._0024Pdb("childBufId not exists bufId" + item2);
			}
		}
	}

	private void _0024dx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		if (!(_0024XW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) is ActorBufAura actorBufAura))
		{
			return;
		}
		List<BattleActorBase> list = actorBufAura._0024IK();
		foreach (BattleActorBase item in list)
		{
			item._0024jcC(actorBufAura._0024lK(), _1, _1, BufSrcType.AuraApply, (BattleActorChar)m_owner, _1, _1, actorBufAura, _1: false, null, _1);
		}
		actorBufAura._0024nK(list);
	}

	private void _0024Dx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		if (_0024XW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) is ActorBufZoc actorBufZoc)
		{
			actorBufZoc._0024av();
		}
	}

	private void _0024ex(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		int num = -1;
		ActorSign _2 = ActorSign.ActorSign_None;
		BattleActorChar battleActorChar = ((_1 != null) ? _1 : ((BattleActorChar)m_owner));
		bool flag = true;
		if (battleActorChar._0024zDC())
		{
			if (!battleActorChar._0024BeC(_1: true, out _2))
			{
				flag = false;
			}
		}
		else
		{
			_2 = battleActorChar._0024gbC();
		}
		if (flag)
		{
			for (int i = 0; i < _1.FuncParams.Count; i += 2)
			{
				if (_1.FuncParams.get_Item(i) == (int)_2)
				{
					num = _1.FuncParams.get_Item(i + 1);
					break;
				}
			}
		}
		if (num < 0)
		{
			if (_1.FuncParams.Count % 2 == 1 && _1.FuncParams.get_Item(_1.FuncParams.Count - 1) == 1)
			{
				return;
			}
			int num2 = _1.FuncParams.Count / 2;
			int num3 = m_env._0024NAd(num2);
			num = _1.FuncParams.get_Item(2 * num3 + 1);
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
		if (configDataActorBufInfo != null)
		{
			_0024vW(configDataActorBufInfo, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
			return;
		}
		DebugUtility._0024Pdb("AttachBufGodDemonBatch BufId conf error bufId：{0}", num);
	}

	protected List<ActorBufBase> _0024Ex(BufDetachPeriod _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.DetachPeriod == _1)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	private void _0024TlC(ActorBufBase _1)
	{
		_0024fx(_1);
	}

	void IBattleActorBufContainer._0024JcC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TlC
		this._0024TlC(_1);
	}

	private void _0024ulC(int _1)
	{
		_0024Gx(_1);
	}

	void IBattleActorBufContainer._0024kcC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ulC
		this._0024ulC(_1);
	}

	public void _0024KcC(ActorBufBase _1, int _1)
	{
		if (_1._0024VK() == BufFuncType.BufFuncType_Pack && _1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024KcC(item, _1);
			}
		}
		if (!m_bufList.Contains(_1) || _1 < 1)
		{
			return;
		}
		int num = _1._0024xK();
		if (_1 >= num)
		{
			if (_1.Config.CanBeDispersed || _1.Config.FuncType == BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel)
			{
				_0024fx(_1);
				return;
			}
			_1 = num - 1;
		}
		_1._0024il(_1);
		m_env._0024Jab(m_owner as BattleActorBase, _1);
	}

	protected void _0024fx(ActorBufBase _1, bool _1 = false)
	{
		if ((m_bufList.Contains(_1) && _0024Fx(_1, _1)) || !m_bufList.Contains(_1) || m_detachBufList.Contains(_1))
		{
			return;
		}
		m_detachBufList.Add(_1);
		_0024Lx(_1, _1);
		m_detachBufList.Remove(_1);
		if (_1._0024zK() != null)
		{
			_0024fx(_1._0024zK());
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			if (!(_1 is ActorBufPack actorBufPack))
			{
				return;
			}
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (m_bufList.Contains(item))
				{
					_0024Lx(item, _1);
					if (item._0024VK() == BufFuncType.BufFuncType_Aura && item is ActorBufAura actorBufAura)
					{
						_0024qx(actorBufAura);
					}
					_0024gx(item, _1);
				}
			}
			_0024gx(_1, _1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			if (_1 is ActorBufAura actorBufAura2)
			{
				_0024qx(actorBufAura2);
				_0024gx(_1, _1);
			}
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			if (_1 is ActorBufZoc actorBufZoc)
			{
				_0024rx(actorBufZoc);
				_0024gx(_1, _1);
			}
		}
		else
		{
			_0024gx(_1, _1);
		}
	}

	private bool _0024Fx(ActorBufBase _1, bool _1)
	{
		ActorBufBase actorBufBase = _1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		foreach (ActorBufReviveAfterDead item in _0024WBC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
		{
			if (!item.IsRevivePending)
			{
				continue;
			}
			for (ActorBufBase actorBufBase2 = item; actorBufBase2 != null; actorBufBase2 = actorBufBase2._0024zK())
			{
				if (actorBufBase2 == actorBufBase)
				{
					if (_0024Ol == null)
					{
						_0024Ol = new List<KeyValuePair<ActorBufBase, bool>>();
					}
					if (!_0024Ol.Any((KeyValuePair<ActorBufBase, bool> keyValuePair) => keyValuePair.Key == _1))
					{
						_0024Ol.Add(new KeyValuePair<ActorBufBase, bool>(_1, _1));
					}
					return true;
				}
			}
		}
		return false;
	}

	public void _0024UlC()
	{
		foreach (ActorBufReviveAfterDead item in _0024WBC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
		{
			item.IsRevivePending = false;
		}
		List<KeyValuePair<ActorBufBase, bool>> list = _0024Ol;
		_0024Ol = null;
		if (list == null)
		{
			return;
		}
		foreach (KeyValuePair<ActorBufBase, bool> item2 in list)
		{
			_0024fx(item2.Key, item2.Value);
		}
	}

	private void _0024gx(ActorBufBase _1, bool _1 = false)
	{
		_0024Ax(_1);
		_1._0024pFC();
		m_env._0024jab(m_owner as BattleActorBase, _1);
		if (_0024pl != null)
		{
			_0024pl(0);
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		_0024yW(battleActorChar, _1);
		_0024YW(battleActorChar, _1);
		LogicEventBufDetach logicEventBufDetach = new LogicEventBufDetach(_1, _1);
		_0024Ll._0024wbC(logicEventBufDetach);
		BattleEventBufDetach battleEventBufDetach = new BattleEventBufDetach(battleActorChar._0024EbC(), _1._0024wK());
		m_env._0024pAd(battleEventBufDetach);
		if (battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer && _1._0024wK() == 741086019)
		{
			string text = battleTeamPlayer._0024IIA();
			DebugUtility._0024Odb("DetachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}", battleActorChar._0024EbC(), _1._0024wK(), battleActorChar._0024WbC(), text);
		}
	}

	protected void _0024Gx(int _1)
	{
		ActorBufBase actorBufBase = _0024QBC(_1);
		if (actorBufBase != null)
		{
			_0024fx(actorBufBase);
		}
	}

	private int _0024vlC(BufCategory _1, int _1, bool _1)
	{
		return _0024LcC(new BufCategory[1] { _1 }, _1, _1);
	}

	int IBattleActorBufContainer._0024lcC(BufCategory _1, int _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vlC
		return this._0024vlC(_1, _1, _1);
	}

	public int _0024LcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false)
	{
		return _0024hx(_1, _1, _1, _1, _1: false, null, _1);
	}

	public int _0024mcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false)
	{
		return _0024hx(_1, _1, _1, _1, _1, _1, _1);
	}

	protected int _0024hx(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false, Func<ActorBufBase, bool> _1 = null, bool _1 = false)
	{
		if (_1 == 0)
		{
			return 0;
		}
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((buf.Config.CanBeDispersed | _1) && buf._0024Dl(_1) && (_1 == null || buf._0024bl() == _1) && (_1 == null || _1(buf)) && (!_1 || buf._0024GgC()))
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return 0;
		}
		int i = 0;
		int num2 = 0;
		ShuffleTools._0024wf(m_env, list, out var _2);
		ActorBufPreventDisperseBufProcessWithBufLevel actorBufPreventDisperseBufProcessWithBufLevel = null;
		List<BufCategory> list2 = new List<BufCategory>();
		int num3 = 0;
		List<ActorBufPreventDisperseBufProcessWithBufLevel> list3 = null;
		if (_1)
		{
			foreach (ActorBufPreventDisperseBufProcessWithBufLevel item in _0024sW<ActorBufPreventDisperseBufProcessWithBufLevel>(BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel))
			{
				if (!item._0024Yq(_1))
				{
					continue;
				}
				if (item._0024yq())
				{
					if (list3 == null)
					{
						list3 = new List<ActorBufPreventDisperseBufProcessWithBufLevel>();
					}
					list3.Add(item);
				}
				else if (actorBufPreventDisperseBufProcessWithBufLevel == null)
				{
					actorBufPreventDisperseBufProcessWithBufLevel = item;
					num3 = actorBufPreventDisperseBufProcessWithBufLevel._0024xK();
					list2 = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(actorBufPreventDisperseBufProcessWithBufLevel._0024Xq()).Categories;
				}
			}
		}
		if (_1 && (actorBufPreventDisperseBufProcessWithBufLevel != null || list3 != null))
		{
			if (num == int.MaxValue)
			{
				num = _2.Count;
			}
			List<ActorBufBase> list4 = new List<ActorBufBase>();
			for (; i < num; i++)
			{
				foreach (ActorBufBase item2 in _2)
				{
					if (list4.Contains(item2) || _0024QBC(item2._0024wK()) == null)
					{
						continue;
					}
					bool flag = false;
					if (item2.Config.CanBePreventDisperse && list3 != null)
					{
						foreach (ActorBufPreventDisperseBufProcessWithBufLevel item3 in list3)
						{
							if (item3._0024Yq(_1))
							{
								RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(item3._0024Xq()).Categories;
								if (item2._0024dl(categories))
								{
									flag = true;
									break;
								}
							}
						}
					}
					if (flag)
					{
						list4.Add(item2);
					}
					else if (num3 > 0 && actorBufPreventDisperseBufProcessWithBufLevel._0024CgC() && item2.Config.CanBePreventDisperse && item2._0024dl(list2))
					{
						num3--;
						_0024KcC(actorBufPreventDisperseBufProcessWithBufLevel, 1);
					}
					else
					{
						list4.Add(item2);
						num2++;
						_0024fx(item2);
					}
					break;
				}
			}
		}
		else
		{
			foreach (ActorBufBase item4 in _2)
			{
				if (i >= num)
				{
					break;
				}
				if (_0024QBC(item4._0024wK()) != null)
				{
					i++;
					num2++;
					_0024fx(item4);
				}
			}
		}
		return num2;
	}

	public int _0024UcC(int _1, int _1, bool _1)
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_1);
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024Pdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _1);
			return 0;
		}
		return _0024LcC(configDataBufCategorySetInfo.Categories, _1, _1);
	}

	public int _0024vcC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		return _0024hx(_1, _1, _1, _1, _1: true);
	}

	public int _0024McC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			return 0;
		}
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((_1 == 1 && (!buf._0024Zl() || buf.TurnAfterSteal != 0)) || (_1 == 1 && buf._0024Il()))
			{
				continue;
			}
			if (_1 == 0)
			{
				if (buf._0024Dl(_1) && buf.Config.LifeTime > 0)
				{
					if (list == null)
					{
						list = new List<ActorBufBase>();
					}
					list.Add(buf);
				}
			}
			else if (buf._0024wK() == _1 && buf.Config.LifeTime > 0)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return 0;
		}
		int num2 = 0;
		ShuffleTools._0024wf(m_env, list, out var _2);
		foreach (ActorBufBase item in _2)
		{
			if (num2 >= num)
			{
				break;
			}
			if (!item._0024kl() && !item._0024Ol())
			{
				num2++;
				switch (_1)
				{
				case 0:
					item._0024egC(_1);
					break;
				case 1:
					item._0024egC(-_1);
					break;
				}
				_0024tcC(item, _1: false);
			}
		}
		return num2;
	}

	public int _0024ncC(IEnumerable<BufCategory> _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			return 0;
		}
		List<ActorBufBase> list = new List<ActorBufBase>();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1 == 0)
			{
				if (buf._0024Dl(_1))
				{
					list.Add(buf);
				}
			}
			else if (buf._0024wK() == _1)
			{
				list.Add(buf);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		ShuffleTools._0024wf(m_env, list, out var _2);
		int num2 = ((_1 > 0) ? _1 : int.MaxValue);
		foreach (ActorBufBase item in _2)
		{
			if (num >= num2)
			{
				break;
			}
			item._0024Jl();
			num++;
		}
		return num;
	}

	public void _0024NcC(int _1, int _1, int _1)
	{
		ActorBufBase actorBufBase = _0024QBC(_1);
		if (actorBufBase != null)
		{
			_0024vW(actorBufBase.Config, _1, actorBufBase._0024Fl(), actorBufBase.SrcType, actorBufBase._0024bl(), actorBufBase._0024Bl(), actorBufBase._0024cl(), actorBufBase._0024Cl(), _1: false, null, _1: true);
		}
	}

	private List<BufCategory> _0024VlC()
	{
		List<BufCategory> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.IgnoreTargetCategories.Count == 0 || !buf._0024CgC())
			{
				continue;
			}
			foreach (BufCategory ignoreTargetCategory in buf.Config.IgnoreTargetCategories)
			{
				if (list == null)
				{
					list = new List<BufCategory>();
				}
				if (!list.ContainsForBufCategory(ignoreTargetCategory))
				{
					list.Add(ignoreTargetCategory);
				}
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufCategoryList;
		}
		return list;
	}

	List<BufCategory> IBattleActorBufContainer._0024ocC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VlC
		return this._0024VlC();
	}

	private void _0024wlC(int _1)
	{
		int num = m_compBasicCommon._0024YiC();
		if (num != _1)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num);
			List<int> list = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list2 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			_0024pcC(BufSrcType.TalentPassiveSkill, list, list2);
			int? num2 = null;
			if (configDataPassiveSkillInfo2 != null)
			{
				num2 = _1;
			}
			m_compBasicCommon._0024fIC(num2);
		}
	}

	void IBattleActorBufContainer._0024OcC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wlC
		this._0024wlC(_1);
	}

	public void _0024pcC(BufSrcType _1, List<int> _1, List<int> _1)
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return;
		}
		List<int> list = _1.ListExcept(_1);
		List<int> list2 = _1.ListExcept(_1);
		foreach (int item in list)
		{
			ActorBufBase actorBufBase = battleActorChar._0024QBC(item);
			if (actorBufBase != null)
			{
				battleActorChar._0024JcC(actorBufBase);
			}
		}
		foreach (int item2 in list2)
		{
			battleActorChar._0024jcC(item2, 1, -1, _1, battleActorChar, null, null, null);
		}
	}

	private void _0024WlC(ActorBufBase _1)
	{
		if (_1 is IActorBufWithCountLimit actorBufWithCountLimit)
		{
			int num = actorBufWithCountLimit._0024AGC();
			if (num > 0)
			{
				for (int num2 = m_bufListAsSrcActor.Count - 1; num2 >= 0; num2--)
				{
					ActorBufBase actorBufBase = m_bufListAsSrcActor.get_Item(num2);
					if (actorBufBase._0024VK() == _1._0024VK())
					{
						if (actorBufBase._0024al() == _1._0024al())
						{
							m_bufListAsSrcActor.set_Item(num2, _1);
							return;
						}
						if (num <= 1)
						{
							actorBufBase._0024al()._0024JcC(actorBufBase);
							break;
						}
						num--;
					}
				}
			}
		}
		m_bufListAsSrcActor.Add(_1);
	}

	void IBattleActorBufContainer._0024PcC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WlC
		this._0024WlC(_1);
	}

	private void _0024xlC(ActorBufBase _1)
	{
		int num = m_bufListAsSrcActor.FindIndex((ActorBufBase actorBufBase) => actorBufBase._0024WK() == _1._0024WK() && actorBufBase._0024al()._0024EbC() == _1._0024al()._0024EbC());
		if (num >= 0)
		{
			m_bufListAsSrcActor.RemoveAt(num);
		}
	}

	void IBattleActorBufContainer._0024qcC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xlC
		this._0024xlC(_1);
	}

	public void _0024QcC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new()
	{
		foreach (ActorBufBase item in m_bufListAsSrcActor)
		{
			if (item._0024VK() == BufFuncType.BufFuncType_ExtraSkillRange && item is ActorBufExtraSkillRange actorBufExtraSkillRange && actorBufExtraSkillRange._0024CgC())
			{
				BattleActorChar battleActorChar = actorBufExtraSkillRange._0024al();
				if (battleActorChar != null && !battleActorChar._0024sEC())
				{
					actorBufExtraSkillRange._0024WO(ref _1, _1, _1, _1);
				}
			}
		}
	}

	public bool _0024rcC(HealInfo _1)
	{
		if (_0024uW(FightLogicFlag.FightLogicFlag_HealDisable) && !_0024Hx())
		{
			_1.m_heal = 0;
			_1.m_showHeal = 0;
			_1.m_flag |= HealInfo.HealFlag.Immune;
			return true;
		}
		return false;
	}

	private bool _0024Hx()
	{
		foreach (ActorBufBase item in _0024sW<ActorBufBase>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024CgC())
			{
				return true;
			}
		}
		foreach (ActorBufBase item2 in _0024sW<ActorBufBase>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024CgC())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024RcC(IBufProvider _1)
	{
		_0024gjC(_1);
		_0024Ix(_1);
	}

	public void _0024scC(BufSrcType _1, int _1)
	{
		List<IBufProvider> list = null;
		foreach (IBufProvider item in _0024ml)
		{
			if (item._0024oIC() == _1 && item is IGetIdentity getIdentity && getIdentity._0024NXC() == _1)
			{
				if (list == null)
				{
					list = new List<IBufProvider>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (IBufProvider item2 in list)
		{
			_0024GjC(item2);
		}
		foreach (IBufProvider item3 in list)
		{
			foreach (int item4 in item3._0024OIC())
			{
				ActorBufBase actorBufBase = _0024QBC(item4);
				if (actorBufBase != null && actorBufBase.SrcType == _1)
				{
					_0024fx(actorBufBase);
				}
			}
		}
	}

	public void _0024ScC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1)
	{
		if (m_compBasicCtx._0024QbC() || _1 == 0)
		{
			return;
		}
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((!_1 || (buf._0024Zl() && buf.TurnAfterSteal == 0)) && buf._0024Dl(_1) && buf.Config.LifeTime > 0)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return;
		}
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		List<ActorBufBase> _2;
		if (list.Count > num)
		{
			ShuffleTools._0024Vf(m_env, list, out _2);
		}
		else
		{
			_2 = list;
		}
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (num2 >= num)
			{
				break;
			}
			num2++;
			if (_1)
			{
				_0024ILC(item, _1);
			}
			else
			{
				_0024KcC(item, _1);
			}
		}
	}

	public bool _0024tcC(ActorBufBase _1, bool _1)
	{
		if (_1 || _1._0024kl() || _1._0024Ol())
		{
			_0024Kx(_1);
			_0024fx(_1);
			return true;
		}
		return false;
	}

	public void _0024TcC()
	{
		if (OwnerChar._0024RNC()._0024sEC() && _0024Sl)
		{
			_0024ox();
			m_bufAreaApplys.Clear();
			m_bufList.Clear();
			_0024Ml = 0;
			_0024nl = false;
			_0024Nl.Clear();
			m_bufAuras.Clear();
			m_bufAuraApplys.Clear();
			m_bufZocs.Clear();
			m_bufSignChanges.Clear();
			_0024ol = 0;
			_0024sl = true;
		}
	}

	public void _0024ucC()
	{
		_0024Sl = true;
	}

	private int _0024XlC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1)
	{
		ShuffleTools._0024Vf(m_env, _1._0024uBC(), out var _2);
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (item._0024kl() || !item.Config.CanSteal || !item._0024Dl(_1))
			{
				continue;
			}
			IBattleActorCompOwner battleActorCompOwner;
			if (item._0024bl() == null)
			{
				battleActorCompOwner = m_owner;
			}
			else
			{
				IBattleActorCompOwner battleActorCompOwner2 = item._0024bl();
				battleActorCompOwner = battleActorCompOwner2;
			}
			IBattleActorCompOwner battleActorCompOwner3 = battleActorCompOwner;
			_0024jcC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, _1: true);
			if (_1 != null && _1.Count > 0)
			{
				foreach (BattleActorBase item2 in _1)
				{
					item2._0024jcC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, _1: true);
				}
			}
			if (item.Config.CanBeDispersed)
			{
				_1._0024JcC(item);
			}
			num2++;
			if (num2 >= num)
			{
				break;
			}
		}
		return num2;
	}

	int IBattleActorBufContainer._0024VcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XlC
		return this._0024XlC(_1, _1, _1, _1);
	}

	private void _0024ylC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		ShuffleTools._0024Vf(m_env, _1._0024uBC(), out var _2);
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (item.Config.CanSteal && item._0024Dl(_1))
			{
				if (item._0024bl() == null)
				{
					_0024jcC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null);
				}
				else
				{
					_0024jcC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl());
				}
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
	}

	void IBattleActorBufContainer._0024wcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ylC
		this._0024ylC(_1, _1, _1);
	}

	private int _0024YlC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		ShuffleTools._0024Vf(m_env, _1._0024uBC(), out var _2);
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (item.Config.CanSteal && item._0024Dl(_1))
			{
				_0024jcC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null, _1: true);
				if (item.Config.CanBeDispersed)
				{
					_1._0024JcC(item);
				}
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		return num2;
	}

	int IBattleActorBufContainer._0024WcC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YlC
		return this._0024YlC(_1, _1, _1);
	}

	public void _0024xcC()
	{
		_0024XcC(null);
	}

	public void _0024XcC(IEnumerable<int> _1)
	{
		foreach (ActorBufBase item in m_bufList.ToList())
		{
			bool flag = false;
			if (_1 != null)
			{
				foreach (int item2 in _1)
				{
					if (item2 == item._0024wK())
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				_0024fx(item);
			}
		}
	}

	public void _0024ycC()
	{
		foreach (ActorBufBase item in m_bufList.ToList())
		{
			if (item.Config.CanBeDispersed)
			{
				_0024fx(item);
			}
		}
	}

	public bool _0024zlC()
	{
		if (_0024sl)
		{
			_0024ix();
		}
		return _0024Ql;
	}

	public bool _0024ZlC()
	{
		return _0024uW(FightLogicFlag.FightLogicFlag_QingKungDisable);
	}

	public bool _0024aLC()
	{
		if (_0024sl)
		{
			_0024ix();
		}
		return _0024ql;
	}

	public bool _0024zcC()
	{
		if (_0024sl)
		{
			_0024ix();
		}
		return _0024rl;
	}

	public bool _0024ALC()
	{
		if (_0024sl)
		{
			_0024ix();
		}
		return _0024Rl;
	}

	private void _0024ix()
	{
		_0024ql = _0024uW(FightLogicFlag.FightLogicFlag_Jump) && (!_0024uW(FightLogicFlag.FightLogicFlag_JumpDisable) || _0024uW(FightLogicFlag.FightLogicFlag_IgnoreJumpDisable));
		_0024rl = _0024uW(FightLogicFlag.FightLogicFlag_MoveRapid);
		_0024Ql = _0024uW(FightLogicFlag.FightLogicFlag_QingKung) && !_0024uW(FightLogicFlag.FightLogicFlag_QingKungDisable);
		_0024Rl = _0024uW(FightLogicFlag.FightLogicFlag_MoveThroughMoreEnemys);
		_0024sl = false;
	}

	public void _0024gjC(IBufProvider _1)
	{
		if (!_0024ml.Contains(_1))
		{
			_0024ml.Add(_1);
		}
	}

	public void _0024GjC(IBufProvider _1)
	{
		if (_0024ml.Contains(_1))
		{
			_0024ml.Remove(_1);
		}
	}

	public void _0024bLC()
	{
		foreach (IBufProvider item in _0024ml)
		{
			_0024Ix(item);
		}
		m_env._0024bab();
		m_env._0024iZC();
	}

	protected void _0024Ix(IBufProvider _1)
	{
		if (_1._0024oIC() == BufSrcType.SkillSelf)
		{
			foreach (ActorSkillBase item in (_1 as IBattleActorCompBufProviderPostiveSkill)._0024uLC())
			{
				foreach (int item2 in item._0024OIC())
				{
					_0024jcC(item2, 1, -1, _1._0024oIC(), (BattleActorChar)m_owner, item, null, null);
				}
			}
			return;
		}
		if (_1._0024oIC() == BufSrcType.PassiveSkill)
		{
			foreach (ActorPassiveSkill item3 in (_1 as IBattleActorCompBufProviderPassiveSkill)._0024TLC())
			{
				foreach (int item4 in item3._0024OIC())
				{
					_0024jcC(item4, 1, -1, _1._0024oIC(), (BattleActorChar)m_owner, null, item3, null);
				}
			}
			return;
		}
		if (_1._0024oIC() == BufSrcType.TalentPassiveSkill)
		{
			foreach (int item5 in _1._0024OIC())
			{
				IBattleActorCompTalent battleActorCompTalent = _1 as IBattleActorCompTalent;
				_0024jcC(item5, 1, -1, _1._0024oIC(), (BattleActorChar)m_owner, null, battleActorCompTalent._0024JeC(), null);
			}
			return;
		}
		foreach (int item6 in _1._0024OIC())
		{
			_0024jcC(item6, 1, -1, _1._0024oIC(), (BattleActorChar)m_owner, null, null, null);
		}
	}

	public bool _0024BLC()
	{
		if (_0024uW(FightLogicFlag.FightLogicFlag_MoveDisable))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_MoveDisableSP))
		{
			return true;
		}
		if (_0024gcC(true, true))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024cLC()
	{
		if (_0024gcC(true, true))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024CLC()
	{
		if (_0024gcC(false, true))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024ZcC()
	{
		if (_0024gcC(false, true))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024aCC()
	{
		if (_0024uW(FightLogicFlag.FightLogicFlag_Weak))
		{
			return true;
		}
		return false;
	}

	public bool _0024ACC(BattleActorBase _1)
	{
		if (_0024bCC(_1))
		{
			return true;
		}
		if (_0024uW(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
		{
			return false;
		}
		List<BufCategory> list = _1?._0024ocC();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(FightLogicFlag.FightLogicFlag_ImmuneEnemySelect, _1: true, list))
			{
				RepeatedField<int> fightLogicFlagParams = buf.Config.FightLogicFlagParams;
				if (fightLogicFlagParams == null || fightLogicFlagParams.Count != 1 || _1 == null || !_1._0024fCC((BufCategory)fightLogicFlagParams.get_Item(0)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024bCC(BattleActorBase _1)
	{
		if (_1 != null && m_compBasicCtx._0024EbC() == _1._0024EbC())
		{
			return false;
		}
		return _0024uW(FightLogicFlag.FightLogicFlag_ImmuneSkillAndBufSelect);
	}

	public bool _0024BCC(BattleActorBase _1, bool _1 = false)
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (_1)
		{
			DebugUtility._0024Pdb("CanSelectEnemy targetId={0} owner={1} start", _1._0024EbC(), battleActorBase._0024EbC());
		}
		if (_1._0024ACC(battleActorBase))
		{
			if (_1)
			{
				DebugUtility._0024Pdb("CanSelectEnemy targetId={0} IsImmuneEnemySelect", _1._0024EbC());
			}
			return false;
		}
		foreach (ActorBufImmuneSelectSrcActor item in _0024sW<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (!item._0024CgC())
			{
				continue;
			}
			if (_1)
			{
				DebugUtility._0024Pdb("CanSelectEnemy targetId={0} ImmuneSelectSrcActor bufId={0}", _1._0024EbC(), item._0024wK());
			}
			if (item._0024bl() == _1 && !_1._0024FcC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
			{
				if (_1)
				{
					DebugUtility._0024Pdb("CanSelectEnemy targetId={0} HasBufWithFightLogicFlag BanImmuneSelect", _1._0024EbC());
				}
				return false;
			}
		}
		if (!_0024jx(battleActorBase, _1, _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024jx(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<ActorBufBase> list2 = _0024tW(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (list2.Count > 0)
		{
			foreach (ActorBufBase item2 in list2)
			{
				if (item2._0024CgC())
				{
					if (item2._0024bl() == _1)
					{
						return true;
					}
					BattleActorChar item = item2._0024bl();
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					if (_1)
					{
						DebugUtility._0024Pdb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectSrcActor bufId={0}", _1._0024EbC(), item2._0024wK());
					}
				}
			}
		}
		List<BattleActorChar> list3 = m_env._0024NqC();
		List<ActorBufBase> list4 = _0024tW(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (list4.Count > 0)
		{
			foreach (ActorBufBase item3 in list4)
			{
				if (!item3._0024CgC() || item3.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int num = item3.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item4 in list3)
				{
					if (ActorBufTargetFilter._0024VT(_1, item4, num, item3))
					{
						if (item4 == _1)
						{
							return true;
						}
						if (!list.Contains(item4))
						{
							list.Add(item4);
						}
					}
				}
				if (_1)
				{
					DebugUtility._0024Pdb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectWithParam bufId={0}", _1._0024EbC(), item3._0024wK());
				}
			}
		}
		if (list.Count != 0)
		{
			List<bool> list5 = new List<bool>();
			foreach (BattleActorChar item5 in list)
			{
				if (item5 == null)
				{
					list5.Add(item: false);
				}
				else if (item5._0024QbC() || item5._0024sEC())
				{
					list5.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024FyA(item5, _1))
				{
					list5.Add(item: false);
				}
				else
				{
					list5.Add(item: true);
				}
			}
			if (!list5.Contains(item: true))
			{
				return true;
			}
			if (_1)
			{
				DebugUtility._0024Pdb("CheckSelectForOnlySelectTarget targetId={0} false", _1._0024EbC());
			}
			return false;
		}
		return true;
	}

	private bool _0024Jx(BattleActorGroundBuf _1)
	{
		return _1._0024HcC(138, 1, false, false);
	}

	public bool _0024cCC(BattleActorBase _1)
	{
		if (_0024uW(FightLogicFlag.FightLogicFlag_IngoreFogGrid))
		{
			return true;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024XbC()._0024oH();
		bool flag = true;
		if (battleActorGroundBuf == null)
		{
			flag = false;
		}
		else if (!_0024Jx(battleActorGroundBuf))
		{
			flag = false;
		}
		if (!flag)
		{
			return true;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		BattleActorGroundBuf battleActorGroundBuf2 = battleActorBase._0024XbC()._0024oH();
		bool flag2 = true;
		if (battleActorGroundBuf2 == null)
		{
			flag2 = false;
		}
		else if (!_0024Jx(battleActorGroundBuf2))
		{
			flag2 = false;
		}
		if (!BattleTeamTypeRelationship._0024FyA(_1, battleActorBase))
		{
			if (BattleTeamTypeRelationship._0024FyA(battleActorGroundBuf, _1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024FyA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		if (BattleTeamTypeRelationship._0024FyA(_1, battleActorBase))
		{
			if (!BattleTeamTypeRelationship._0024FyA(battleActorGroundBuf, _1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024FyA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public void _0024GCC()
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return;
		}
		foreach (ActorBufAttachBuf4SelfByPosChange item in _0024sW<ActorBufAttachBuf4SelfByPosChange>(BufFuncType.BufFuncType_AttachBuf4SelfByPosChange))
		{
			if (item != null && battleActorBase._0024WbC() != item._0024bk())
			{
				item._0024WFC();
			}
		}
	}

	public bool _0024fCC(BufCategory _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(_1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024FCC(BufCategory _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(_1) && buf.Config.CanBeDispersed)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024gCC(BufCategory _1)
	{
		int num = 0;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(_1) && buf.Config.CanBeDispersed)
			{
				num++;
			}
		}
		return num;
	}

	public void _0024RBC()
	{
		if (m_bufList.Count == 0)
		{
			return;
		}
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			buf._0024gl(_1: true);
			buf._0024hl();
			buf._0024Hl();
			if (buf._0024kl() || buf._0024Ol())
			{
				if (listUsePool == null)
				{
					listUsePool = _0024Nx();
				}
				listUsePool.Add(buf);
			}
			else
			{
				buf._0024ll(1, _1: false);
			}
		}
		if (listUsePool == null)
		{
			return;
		}
		foreach (ActorBufBase item in listUsePool)
		{
			_0024tcC(item, _1: true);
		}
		listUsePool._0024Hf();
	}

	public void _0024sBC()
	{
		if (m_bufList.Count == 0)
		{
			return;
		}
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ol())
			{
				if (listUsePool == null)
				{
					listUsePool = _0024Nx();
				}
				listUsePool.Add(buf);
			}
		}
		if (listUsePool == null)
		{
			return;
		}
		foreach (ActorBufBase item in listUsePool)
		{
			_0024tcC(item, _1: true);
		}
		listUsePool._0024Hf();
	}

	public void _0024SBC()
	{
		foreach (ActorBufBase item in _0024kx(BufSrcType.BattleAssist))
		{
			_0024fx(item);
		}
		List<IBufProvider> list = null;
		foreach (IBufProvider item2 in _0024ml)
		{
			if (item2._0024oIC() == BufSrcType.BattleAssist)
			{
				if (list == null)
				{
					list = new List<IBufProvider>();
				}
				list.Add(item2);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (IBufProvider item3 in list)
		{
			_0024GjC(item3);
		}
	}

	public void _0024tBC()
	{
		List<IBufProvider> list = m_env._0024KZC(m_owner as BattleActorChar);
		foreach (IBufProvider item in list)
		{
			_0024gjC(item);
		}
		foreach (IBufProvider item2 in list)
		{
			_0024Ix(item2);
		}
	}

	public List<ActorBufBase> _0024kx(BufSrcType _1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.SrcType == _1)
			{
				if (list == null)
				{
					list = new List<ActorBufBase>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyBufLst;
		}
		return list;
	}

	protected void _0024Kx(ActorBufBase _1)
	{
		_0024lx(_1);
		if (_1._0024VK() != BufFuncType.BufFuncType_Pack || !(_1 is ActorBufPack actorBufPack))
		{
			return;
		}
		foreach (ActorBufBase item in actorBufPack._0024pP())
		{
			_0024lx(item);
		}
	}

	private void _0024lx(ActorBufBase _1)
	{
		if (!m_bufList.Contains(_1))
		{
			return;
		}
		switch (_1.Config.DetachAction)
		{
		case BufLifeReachAction.BufLifeReachAction_AddBuffSelf:
		{
			foreach (int item in _1.Config.DetachActionParam)
			{
				_0024jcC(item, 1, -1, BufSrcType.BuffApply, m_owner as BattleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = _1.Config.DetachActionParam.get_Item(0);
			m_compBasicCtx._0024sbC(num);
			m_owner._0024tNC()._0024Oab(m_owner as BattleActorChar, num);
			m_owner._0024tNC()._0024iZC();
			break;
		}
		}
	}

	protected void _0024Lx(ActorBufBase _1, bool _1)
	{
		if (!m_bufList.Contains(_1) || _1)
		{
			return;
		}
		switch (_1.Config.AllDetachAction)
		{
		case BufLifeReachAction.BufLifeReachAction_AddBuffSelf:
		{
			foreach (int item in _1.Config.AllDetachActionParam)
			{
				BattleActorChar battleActorChar = _1._0024bl();
				if (battleActorChar == null)
				{
					battleActorChar = m_owner as BattleActorChar;
				}
				_0024jcC(item, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = _1.Config.AllDetachActionParam.get_Item(0);
			m_compBasicCtx._0024sbC(num);
			m_owner._0024tNC()._0024Oab(m_owner as BattleActorChar, num);
			m_owner._0024tNC()._0024iZC();
			break;
		}
		}
	}

	private int _0024mx(int _1)
	{
		return m_compBasicCtx._0024KbC()._0024xiA(_1);
	}

	private void _0024Mx(int _1, int _1 = 1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024KbC();
		battleTeamBase._0024XiA(_1, _1);
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item._0024EbC() != m_compBasicCtx._0024EbC())
			{
				item._0024NcC(_1, _1, battleTeamBase._0024xiA(_1));
			}
		}
	}

	private bool _0024dLC(int _1)
	{
		return (_0024nx() & (1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024HIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dLC
		return this._0024dLC(_1);
	}

	private bool _0024DLC(PropertiesId _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024iIC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024iIC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DLC
		return this._0024DLC(_1);
	}

	private int _0024eLC()
	{
		return _0024nx();
	}

	int IPropertiesProvider._0024IIC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eLC
		return this._0024eLC();
	}

	private int _0024nx()
	{
		if (!_0024nl)
		{
			return _0024Ml;
		}
		int num = 0;
		foreach (ActorBufBase buf in m_bufList)
		{
			num |= ((IPropertiesProvider)buf)._0024IIC();
		}
		_0024Ml = num;
		_0024nl = false;
		return num;
	}

	private bool _0024ELC(PropertiesId _1, out Fix64 _1)
	{
		bool result = false;
		Dictionary<int, Fix64> dictionary = null;
		Dictionary<int, ActorBufPropertiesModifyCombatByOtherCharacterProperties> dictionary2 = null;
		_1 = Fix64.Zero;
		foreach (ActorBufBase buf in m_bufList)
		{
			Fix64 _2;
			if (buf is ActorBufPropertiesModifyCombatByOtherCharacterProperties actorBufPropertiesModifyCombatByOtherCharacterProperties && actorBufPropertiesModifyCombatByOtherCharacterProperties._0024fQ())
			{
				if (actorBufPropertiesModifyCombatByOtherCharacterProperties._0024eQ(_1, out _2))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<int, Fix64>();
						dictionary2 = new Dictionary<int, ActorBufPropertiesModifyCombatByOtherCharacterProperties>();
					}
					int key = actorBufPropertiesModifyCombatByOtherCharacterProperties._0024wK();
					if (dictionary.TryGetValue(key, out var value))
					{
						dictionary.set_Item(key, value + _2);
					}
					else
					{
						dictionary.Add(key, _2);
						dictionary2.Add(key, actorBufPropertiesModifyCombatByOtherCharacterProperties);
					}
					result = true;
				}
			}
			else if (((IPropertiesProvider)buf)._0024jIC(_1, out _2))
			{
				_1 += _2;
				result = true;
			}
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Fix64> item in dictionary)
			{
				_1 += dictionary2.get_Item(item.Key)._0024EQ(item.Value);
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024jIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ELC
		return this._0024ELC(_1, out _1);
	}

	private bool _0024fLC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MaxValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024JIC(_1, out Fix64 _2))
			{
				_1 = Formula._0024qF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024JIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fLC
		return this._0024fLC(_1, out _1);
	}

	private bool _0024FLC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MinValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024kIC(_1, out Fix64 _2))
			{
				_1 = Formula._0024PF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024kIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FLC
		return this._0024FLC(_1, out _1);
	}

	private bool _0024gLC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024KIC(_1, out Fix64 _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024KIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gLC
		return this._0024gLC(_1, out _1);
	}

	private bool _0024GLC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024lIC(_1, out Fix64 _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024lIC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GLC
		return this._0024GLC(_1, out _1);
	}

	private void _0024hLC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty += _1;
	}

	void IPropertiesProvider._0024LIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hLC
		this._0024hLC(_1);
	}

	private void _0024HLC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty -= _1;
	}

	void IPropertiesProvider._0024mIC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HLC
		this._0024HLC(_1);
	}

	public int _0024iLC()
	{
		if (_0024Pl <= 0)
		{
			_0024Pl = 1;
		}
		return _0024Pl++;
	}

	public void _0024ILC(ActorBufBase _1, int _1)
	{
		if (_1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024ILC(item, _1);
			}
		}
		_1._0024AL(_1);
		m_env._0024Jab(m_owner as BattleActorBase, _1);
	}

	private List<BattleGrid> _0024jLC()
	{
		if (m_compMap._0024NZc() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleGrid battleGrid = battleActorBase._0024WbC();
		IBattleActorEnv battleActorEnv = m_owner._0024tNC();
		foreach (ActorBufExtraFogVisualFieldRange item in _0024sW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (!item._0024CgC())
			{
				continue;
			}
			SkillFormType skillFormType = item._0024qO();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(battleActorEnv, battleGrid, skillFormType);
			List<BattleGrid> list = new List<BattleGrid>();
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
			listUsePool._0024Hf();
			return list;
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	List<BattleGrid> IBattleActorCompBufContainer._0024SLC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jLC
		return this._0024jLC();
	}

	private bool _0024JLC()
	{
		if (m_compMap._0024NZc() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return false;
		}
		foreach (ActorBufExtraFogVisualFieldRange item in _0024sW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (item._0024CgC())
			{
				return true;
			}
		}
		return false;
	}

	bool IBattleActorCompBufContainer._0024tLC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JLC
		return this._0024JLC();
	}

	protected ListUsePool<ActorBufBase> _0024Nx(int _1 = 1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		return _0024tl._0024jf(_1);
	}

	public ActorBufBase _0024BcC(ActorBufCreateAreaBySelfLocation _1)
	{
		foreach (ActorBufBase bufAreaApply in m_bufAreaApplys)
		{
			if (bufAreaApply._0024Cl() == _1)
			{
				return bufAreaApply;
			}
		}
		return null;
	}

	public void _0024ccC(ActorBufCreateAreaBySelfLocation _1)
	{
		foreach (ActorBufBase item in new List<ActorBufBase>(m_bufAreaApplys))
		{
			if (item._0024Cl() == _1)
			{
				_0024fx(item);
			}
		}
	}

	private void _0024ox()
	{
		_0024Tl = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in _0024wBC<ActorBufCreateAreaBySelfLocation>(BufFuncType.BufFuncType_CreateAreaBySelfLocation))
			{
				_0024fx(item, _1: true);
			}
		}
		finally
		{
			_0024Tl = false;
		}
	}

	public IEnumerable<ActorBufBase> _0024AcC()
	{
		return m_bufAuras;
	}

	public IEnumerable<ActorBufBase> _0024bcC()
	{
		return m_bufAuraApplys;
	}

	public ActorBufBase _0024Ox(int _1)
	{
		foreach (ActorBufBase bufAuraApply in m_bufAuraApplys)
		{
			if (bufAuraApply._0024wK() == _1)
			{
				return bufAuraApply;
			}
		}
		return null;
	}

	private ActorBufBase _0024px(int _1, BattleActorChar _1)
	{
		foreach (ActorBufBase bufAuraApply in m_bufAuraApplys)
		{
			if (bufAuraApply._0024wK() == _1 && bufAuraApply._0024bl() == _1)
			{
				return bufAuraApply;
			}
		}
		return null;
	}

	private ActorBufBase _0024kLC(ActorBufAura _1)
	{
		if (!_0024dCC())
		{
			return null;
		}
		return _0024px(_1._0024lK(), _1._0024al());
	}

	ActorBufBase IBattleActorBufContainer._0024CcC(ActorBufAura _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kLC
		return this._0024kLC(_1);
	}

	public IEnumerable<ActorBufBase> _0024dcC()
	{
		return m_bufZocs;
	}

	public bool _0024CCC()
	{
		return m_bufAuras.Count > 0;
	}

	public bool _0024dCC()
	{
		return m_bufAuraApplys.Count > 0;
	}

	private List<BattleActorBase> _0024Px(ActorBufAura _1)
	{
		if (!_1._0024CgC())
		{
			return EnumerableEmptyRefs.EmptyActorList;
		}
		return _1._0024IK();
	}

	public void _0024eCC()
	{
		foreach (ActorBufAura item in _0024AcC() as List<ActorBufBase>)
		{
			if (item == null)
			{
				continue;
			}
			item._0024iK();
			List<BattleActorBase> list = item._0024NK();
			List<BattleActorBase> list2 = _0024Px(item);
			foreach (BattleActorBase item2 in list)
			{
				if (item2._0024QbC() || list2.Contains(item2))
				{
					continue;
				}
				_0024ul.Clear();
				_0024ul.AddRange(item2._0024bcC());
				foreach (ActorBufBase item3 in _0024ul)
				{
					if (item3 != null && item3._0024Cl() == item)
					{
						item2._0024JcC(item3);
					}
				}
			}
			foreach (BattleActorBase item4 in list2)
			{
				if (item4._0024CcC(item) == null)
				{
					item4._0024jcC(item._0024lK(), 1, -1, BufSrcType.AuraApply, (BattleActorChar)m_owner, null, null, item);
				}
			}
			item._0024nK(list2);
		}
		_0024ul.Clear();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && buf._0024Cl()._0024al() != null && (buf._0024Cl()._0024al()._0024QbC() || buf._0024Cl()._0024al()._0024sEC()))
			{
				_0024ul.Add(buf);
			}
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && !buf._0024Cl()._0024CgC())
			{
				_0024ul.Add(buf);
			}
		}
		foreach (ActorBufBase item5 in _0024ul)
		{
			_0024fx(item5);
		}
		_0024ul.Clear();
	}

	public bool _0024ECC()
	{
		IEnumerable<ActorBufBase> enumerable = _0024AcC();
		bool flag = false;
		foreach (ActorBufAura item in enumerable)
		{
			flag |= _0024qx(item);
		}
		return flag;
	}

	private bool _0024qx(ActorBufAura _1)
	{
		if (_1 == null)
		{
			return false;
		}
		bool result = false;
		List<BattleActorBase> list = _1._0024NK();
		if (list != null)
		{
			foreach (BattleActorBase item in list)
			{
				foreach (ActorBufBase item2 in new List<ActorBufBase>(item._0024bcC()))
				{
					if (item2._0024Cl() == _1)
					{
						item._0024JcC(item2);
						result = true;
					}
				}
			}
		}
		return result;
	}

	public bool _0024DcC()
	{
		return m_bufZocs.Count > 0;
	}

	public void _0024ecC(bool _1 = true)
	{
		if (_1)
		{
			_0024Qx();
		}
		foreach (ActorBufZoc item in _0024dcC())
		{
			item?._0024av();
		}
	}

	private void _0024Qx()
	{
		foreach (ActorBufZoc item in _0024dcC())
		{
			_0024rx(item);
		}
	}

	private void _0024rx(ActorBufZoc _1)
	{
		foreach (BattleGrid item in _1._0024zU())
		{
			foreach (ZocInfo item2 in item._0024tH())
			{
				if (item2.m_zocSrcBuf == _1)
				{
					item._0024uH(item2);
					break;
				}
			}
		}
		_1._0024ZU();
	}

	public void _0024KLC(BattleEvent _1)
	{
		if (_1._0024FYA() != BattleEventType.BattleEventType_ActorShareHp)
		{
			return;
		}
		BattleEventActorShareHp battleEventActorShareHp = _1 as BattleEventActorShareHp;
		foreach (ActorBufActorShareHp item in _0024sW<ActorBufActorShareHp>(BufFuncType.BufFuncType_ActorShareHp))
		{
			item._0024FJ(battleEventActorShareHp.DamageInfo, battleEventActorShareHp.HealInfo);
		}
	}

	public Grid2D? _0024lLC()
	{
		List<ActorBufCanGuardAttack> list = _0024sW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
		if (list.Count == 0)
		{
			return null;
		}
		return list.get_Item(0)._0024rL();
	}

	public List<BattleGrid> _0024LLC()
	{
		List<ActorBufCanGuardAttack> list = _0024sW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
		if (list.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (ActorBufCanGuardAttack item in list)
		{
			if (item == null)
			{
				continue;
			}
			foreach (BattleGrid item2 in item._0024vgC())
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	public void _0024mLC()
	{
		foreach (ActorBufCanGuardAttack item in _0024sW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack))
		{
			_0024Gx(item._0024wK());
		}
	}
}
