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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		OwnerChar._0024RsC()._0024VoC(this);
		_0024Ll = OwnerChar._0024QsC();
		m_compBasicCommon = OwnerChar._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024sl = true;
		return true;
	}

	public ActorBufBase _0024mgC(int _1)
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

	public ActorBufBase _0024MgC(int _1, BattleActorChar _1)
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

	public ActorBufBase _0024pgC(int _1)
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

	private List<ActorBufBase> _0024KPC()
	{
		return m_bufList;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024PgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KPC
		return this._0024KPC();
	}

	private List<ActorBufBase> _0024lPC()
	{
		return _0024Nl;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024qgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lPC
		return this._0024lPC();
	}

	public List<ActorBufBase> _0024QgC()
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

	private IEnumerable<ActorBufBase> _0024LPC()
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

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024rgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LPC
		return this._0024LPC();
	}

	public void _0024tgC(BufFuncType _1, bool _1 = false)
	{
		List<ActorBufTriggerable> list = _0024RW<ActorBufTriggerable>(_1);
		if (_1 && list.Count > 1)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				ActorBufTriggerable actorBufTriggerable = list.get_Item(num);
				if (actorBufTriggerable == null || !actorBufTriggerable._0024sMC())
				{
					list.RemoveAt(num);
				}
			}
		}
		foreach (ActorBufTriggerable item in list)
		{
			item?._0024tkC();
		}
	}

	private List<ActorBufBase> _0024mPC(BufFuncType _1)
	{
		return _0024RW<ActorBufBase>(_1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024RgC(BufFuncType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mPC
		return this._0024mPC(_1);
	}

	public List<T> _0024RgC<T>(BufFuncType _1) where T : ActorBufBase
	{
		return _0024RW<T>(_1);
	}

	public IEnumerable<T> _0024sgC<T>(BufFuncType _1) where T : ActorBufBase
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024VK() == _1)
			{
				yield return buf as T;
			}
		}
	}

	public bool _0024MPC()
	{
		return _0024ol > 0;
	}

	public int _0024SgC()
	{
		using (IEnumerator<ActorBufAttachBufBySuccessiveSkillAfterCastSkill> enumerator = _0024sgC<ActorBufAttachBufBySuccessiveSkillAfterCastSkill>(BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current._0024qk();
			}
		}
		return 0;
	}

	private List<T> _0024RW<T>(BufFuncType _1) where T : ActorBufBase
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

	private List<ActorBufBase> _0024nPC(List<BufFuncType> _1)
	{
		return _0024sW(_1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024TgC(List<BufFuncType> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nPC
		return this._0024nPC(_1);
	}

	private IEnumerable<ActorBufBase> _0024NPC(List<BufFuncType> _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (_1.ContainsForBufFuncType(buf._0024VK()))
			{
				yield return buf;
			}
		}
	}

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024ugC(List<BufFuncType> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NPC
		return this._0024NPC(_1);
	}

	private List<ActorBufBase> _0024sW(List<BufFuncType> _1)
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

	private IEnumerable<ActorBufBase> _0024oPC(BufCategory _1)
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

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024UgC(BufCategory _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oPC
		return this._0024oPC(_1);
	}

	public IEnumerable<ActorBufBase> _0024VgC(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
	{
		return _0024SW(_1, _1, _1);
	}

	public bool _0024aGC()
	{
		return m_bufSignChanges.Count > 0;
	}

	public List<ActorBufBase> _0024AGC()
	{
		return m_bufSignChanges;
	}

	private List<ActorBufBase> _0024SW(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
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

	private List<ActorBufBase> _0024OPC(int _1, List<ActorBufBase> _1)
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

	List<ActorBufBase> IBattleActorBufContainer._0024vgC(int _1, List<ActorBufBase> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OPC
		return this._0024OPC(_1, _1);
	}

	private List<ActorBufBase> _0024tW(Predicate<ActorBufBase> _1)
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

	private bool _0024pPC(FightLogicFlag _1, bool _1)
	{
		return _0024TW(_1, _1);
	}

	bool IBattleActorBufContainer._0024bGC(FightLogicFlag _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pPC
		return this._0024pPC(_1, _1);
	}

	protected bool _0024TW(FightLogicFlag _1, bool _1 = true, List<BufCategory> _1 = null)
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

	public bool _0024BGC(bool _1, bool _1 = true)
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

	public bool _0024cGC(FightLogicFlag _1, List<int> _1, bool _1 = true)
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

	public void _0024CGC(BufDetachPeriod _1)
	{
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.DetachPeriod == _1)
			{
				if (listUsePool == null)
				{
					listUsePool = _0024nx();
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
				_0024Ex(item);
			}
		}
		listUsePool._0024if();
	}

	private bool _0024PPC(int _1, int _1, bool _1, bool _1)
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
				if (buf.Config.ContainsBufCategorySet(_1, configDataBufCategorySetInfo) && (!_1 || buf._0024zkC()))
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

	bool IBattleActorBufContainer._0024dGC(int _1, int _1, bool _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PPC
		return this._0024PPC(_1, _1, _1, _1);
	}

	public int _0024DGC(int _1, bool _1 = false)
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

	public ActorBufExtraMove _0024eGC()
	{
		if (!(m_owner is IBattleActorCharCompOwner battleActorCharCompOwner))
		{
			return null;
		}
		int num = 0;
		ActorBufExtraMove result = null;
		foreach (ActorBufExtraMove item in _0024RW<ActorBufExtraMove>(BufFuncType.BufFuncType_ExtraMove))
		{
			if (!item._0024sMC())
			{
				continue;
			}
			if (item.Config.FuncParams.get_Item(0) == -1)
			{
				int num2 = battleActorCharCompOwner._0024msC()._0024zIC();
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -2)
			{
				int num3 = battleActorCharCompOwner._0024msC()._0024DPC();
				if (num3 > num)
				{
					num = num3;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -3)
			{
				int num4 = battleActorCharCompOwner._0024msC()._0024CjC() * 1000;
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

	public void _0024EGC(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true, bool _1 = true)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo != null)
		{
			_0024UW(configDataActorBufInfo, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1);
			return;
		}
		DebugUtility._0024rdb("BufId conf error bufId：{0}", _1);
	}

	private bool _0024uW(int _1, int _1)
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

	private void _0024UW(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		_0024vW(_1, _1, _1, _1, _1, _1, _1, _1);
		if (_1.FuncType == BufFuncType.BufFuncType_Batch)
		{
			_0024bx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_BatchRandom)
		{
			_0024Bx(_1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			_0024cx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Aura)
		{
			_0024Cx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_Zoc)
		{
			_0024dx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else if (_1.FuncType == BufFuncType.BufFuncType_GodDemonBatch)
		{
			_0024Dx(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
		else
		{
			_0024xW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	private void _0024vW(ConfigDataActorBufInfo _1, int _1, int _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1)
	{
		BattleActorChar battleActorChar = null;
		if (_1 != null)
		{
			battleActorChar = _1;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024ysC() as BattleActorChar;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024ysC() as BattleActorChar;
		}
		else if (_1 != null)
		{
			battleActorChar = _1._0024al();
		}
		if (battleActorChar == null)
		{
			return;
		}
		foreach (ActorBufBase item in battleActorChar._0024RgC(BufFuncType.BufFuncType_ProvideExtraBufWhenAttachBuf))
		{
			int num = 0;
			ActorBufProvideExtraBufWhenAttachBuf actorBufProvideExtraBufWhenAttachBuf = item as ActorBufProvideExtraBufWhenAttachBuf;
			if (actorBufProvideExtraBufWhenAttachBuf != null && actorBufProvideExtraBufWhenAttachBuf._0024zkC())
			{
				int num2 = actorBufProvideExtraBufWhenAttachBuf._0024sQ();
				if (num2 != -1)
				{
					ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num2);
					if (_1.IsSubsetOfCategory(configDataBufCategorySetInfo.Categories) && _0024DGC(num2) > 0)
					{
						num = actorBufProvideExtraBufWhenAttachBuf._0024RQ();
					}
				}
				else
				{
					num = actorBufProvideExtraBufWhenAttachBuf._0024RQ();
				}
			}
			if (num != 0)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
				_0024xW(configDataActorBufInfo, _1, _1, BufSrcType.BuffApply, null, null, null, actorBufProvideExtraBufWhenAttachBuf, _1: false, null, _1: false, _1);
				actorBufProvideExtraBufWhenAttachBuf._0024tkC();
			}
		}
	}

	public int _0024VW(ConfigDataActorBufInfo _1, BattleActorChar _1)
	{
		int num = 0;
		if (_1 == null)
		{
			return num;
		}
		foreach (ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe item in _1._0024sgC<ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe>(BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe))
		{
			if (item._0024zkC() && _1.Categories.ContainsForBufCategory((BufCategory)item._0024jJ()))
			{
				num += item._0024JJ();
			}
		}
		return num;
	}

	private static bool _0024wW(ActorBufBase _1, List<BufFuncType> _1)
	{
		if (_1 != null && _1.ContainsForBufFuncType(_1._0024VK()))
		{
			return true;
		}
		return false;
	}

	private bool _0024WW(ActorBufBase _1)
	{
		if (_1 != null && _1._0024al() != m_owner)
		{
			return false;
		}
		return _0024wW(_1, _0024ll);
	}

	private ActorBufBase _0024xW(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		int iD = _1.ID;
		bool flag = true;
		int num = _1;
		ReplaceRule replaceRule = _1.ReplaceRule;
		ActorBufBase actorBufBase = null;
		PropertiesCache propertiesCache = null;
		if (_0024WGC(_1))
		{
			return null;
		}
		if (!_0024WW(_1))
		{
			foreach (BufCategory category in _1.Categories)
			{
				if (_0024YW(category))
				{
					if (_1 != BufSrcType.AuraApply && _1 != BufSrcType.AreaApply && _1 != BufSrcType.FacilityApply)
					{
						m_env._0024Jab(m_owner as BattleActorBase, ProcessImmuneType.Buf);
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
			_0024Nx();
		}
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Priority:
		{
			int num3 = ((_1 > 0) ? _1 : _1.LifeTime);
			num3 += _0024VW(_1, _1);
			foreach (ActorBufBase buf in m_bufList)
			{
				if (buf.Config.SubType == _1.SubType)
				{
					if (_1.Priority > buf.Config.Priority)
					{
						actorBufBase = buf;
						break;
					}
					if (_1.Priority == buf.Config.Priority && _0024uW(num3, buf._0024Fl()))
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
			actorBufBase = _0024mgC(iD);
			break;
		case ReplaceRule.ReplaceRule_Ignore:
			if (_0024mgC(iD) != null)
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
			ActorBufBase actorBufBase3 = _0024mgC(iD);
			if (actorBufBase3 != null && actorBufBase3._0024xK() <= actorBufBase3.Config.LevelMax)
			{
				actorBufBase = actorBufBase3;
				num += actorBufBase3._0024xK();
				if (num > actorBufBase3.Config.LevelMax)
				{
					num = actorBufBase3.Config.LevelMax;
				}
				_1 = actorBufBase3.SrcType;
				if (actorBufBase3._0024YkC())
				{
					propertiesCache = new PropertiesCache(actorBufBase3._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_AccumulateBySource:
		{
			ActorBufBase actorBufBase4 = _0024MgC(iD, _1);
			if (actorBufBase4 != null && actorBufBase4._0024xK() <= actorBufBase4.Config.LevelMax)
			{
				actorBufBase = actorBufBase4;
				num += actorBufBase4._0024xK();
				if (num > actorBufBase4.Config.LevelMax)
				{
					num = actorBufBase4.Config.LevelMax;
				}
				if (actorBufBase4._0024YkC())
				{
					propertiesCache = new PropertiesCache(actorBufBase4._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_TimeRemain:
		{
			int num2 = ((_1 > 0) ? _1 : _1.LifeTime);
			num2 += _0024VW(_1, _1);
			foreach (ActorBufBase buf4 in m_bufList)
			{
				if (buf4.Config.SubType == _1.SubType)
				{
					if (_0024uW(num2, buf4._0024Fl()))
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
				_0024mx(iD, num);
			}
			num = _0024Lx(iD);
			if (num > _1.LevelMax)
			{
				num = _1.LevelMax;
			}
			ActorBufBase actorBufBase2 = _0024mgC(iD);
			if (actorBufBase2 != null && actorBufBase2._0024xK() <= actorBufBase2.Config.LevelMax)
			{
				actorBufBase = actorBufBase2;
				_1 = actorBufBase2.SrcType;
				if (actorBufBase2._0024YkC())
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
			_0024Ex(actorBufBase, _1: true);
		}
		_0024sl = true;
		if (flag)
		{
			ActorBufBase actorBufBase7 = _0024zW(iD, num, _1, _1, _1, _1, _1, _1, propertiesCache);
			if (actorBufBase7 != null)
			{
				if (_1 == null && m_env._0024iDd() == m_owner && _1 != BufSrcType.EventApplyNoExtraLifeTime)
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
				m_env._0024kab(m_owner as BattleActorBase, actorBufBase7, 0, 0, flag2, _1);
				actorBufBase7._0024IkC(m_owner as BattleActorChar);
				actorBufBase7._0024CKC(m_owner as BattleActorChar);
				if (_0024pl != null)
				{
					_0024pl(0);
				}
				BattleActorChar battleActorChar = m_owner as BattleActorChar;
				_0024XW(battleActorChar, actorBufBase7);
				_0024yW(battleActorChar, actorBufBase7);
				LogicEventBufAttach logicEventBufAttach = new LogicEventBufAttach(actorBufBase7);
				_0024Ll._0024sFC(logicEventBufAttach);
				BattleEventBufAttach battleEventBufAttach = new BattleEventBufAttach(actorBufBase7._0024al()._0024AFC(), actorBufBase7._0024wK(), actorBufBase7._0024xK(), _1);
				m_env._0024rfd(battleEventBufAttach);
				if (battleActorChar._0024GFC() is BattleTeamPlayer battleTeamPlayer && iD == 741086019)
				{
					string text = battleTeamPlayer._0024EIA();
					DebugUtility._0024qdb("AttachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}, attach level:{4}, level:{5}", battleActorChar._0024AFC(), iD, battleActorChar._0024SFC(), text, _1, actorBufBase7._0024xK());
				}
				return actorBufBase7;
			}
		}
		return null;
	}

	public void _0024XW(BattleActorChar _1, ActorBufBase _1)
	{
		if (_1._0024OKC() && _1 != null)
		{
			if (_1._0024rfC())
			{
				m_env._0024Qab(_1, _1._0024zFC(), _1.GetCurrHp());
			}
			_1._0024BjC();
		}
	}

	private void _0024yW(BattleActorChar _1, ActorBufBase _1)
	{
		if (m_compMap._0024jeC() != BattleFogVisualFieldRuleType.FixByCareerType)
		{
			if (_1._0024aL())
			{
				_1._0024VI(null, null);
			}
			if ((_1.Config.CanChangeFogVisualField || _1.Config.FuncType == BufFuncType.BufFuncType_ExtraFogVisualFieldRange) && m_compMap._0024jeC() == BattleFogVisualFieldRuleType.ModifyByBuf)
			{
				_1._0024VI(null, null);
			}
		}
	}

	private bool _0024YW(BufCategory _1)
	{
		foreach (ActorBufImmune item in _0024RW<ActorBufImmune>(BufFuncType.BufFuncType_Immune))
		{
			if (!item._0024zkC())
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

	private ActorBufBase _0024zW(int _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, PropertiesCache _1)
	{
		ActorBufBase actorBufBase = ActorBufFactory._0024YO(_0024EqC(), _1, _1, _1, _1, _1, _1, _1, _1);
		if (actorBufBase != null)
		{
			if (!actorBufBase._0024OKC())
			{
				if (_1 != null)
				{
					if (_1._0024ysC() != m_owner)
					{
						actorBufBase._0024wl(_1._0024tCA());
						if (_1._0024ysC() != null)
						{
							PropertiesCache propertiesCache = new PropertiesCache(((IBattleActorCompOwner)_1._0024ysC())._0024RsC());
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
								PropertiesCache propertiesCache3 = new PropertiesCache(((IBattleActorCompOwner)_1._0024al())._0024RsC());
								actorBufBase._0024Xl(propertiesCache3, _1);
							}
						}
					}
					if (!flag && _1 != null && _1 != m_owner)
					{
						PropertiesCache propertiesCache4 = new PropertiesCache(((IBattleActorCompOwner)_1)._0024RsC());
						actorBufBase._0024wl(propertiesCache4);
						actorBufBase._0024Xl(propertiesCache4, _1);
					}
				}
			}
			_0024ZW(actorBufBase);
		}
		else
		{
			DebugUtility._0024rdb("ActorBufFactory.CreateActorBuf fail bufId:{0}", _1);
		}
		return actorBufBase;
	}

	private void _0024ZW(ActorBufBase _1)
	{
		m_bufList.Add(_1);
		_0024nl = true;
		if (_0024Ax(_1._0024VK()))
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

	private void _0024ax(ActorBufBase _1)
	{
		m_bufList.Remove(_1);
		_0024nl = true;
		if (_0024Ax(_1._0024VK()))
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

	private static bool _0024Ax(BufFuncType _1)
	{
		if (_1 != BufFuncType.BufFuncType_NoSensation)
		{
			return _1 == BufFuncType.BufFuncType_NoSensationCategorySet;
		}
		return true;
	}

	private void _0024bx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		foreach (int funcParam in _1.FuncParams)
		{
			if (funcParam == _1.ID)
			{
				DebugUtility._0024rdb("AttachBufBatch budId:{0} child buf:{1} is same", _1.ID, funcParam);
			}
			else if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(funcParam) != null)
			{
				_0024EGC(funcParam, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
			}
			else
			{
				DebugUtility._0024rdb("AttachBufBatch budId:{0} child buf:{1} is null", _1.ID, funcParam);
			}
		}
	}

	private void _0024Bx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1)
	{
		ConfigDataBufRandomGroupInfo randomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(_1.FuncParams.get_Item(0));
		if (randomGroupInfo == null)
		{
			DebugUtility._0024rdb("randomGroupInfo is null budId:{0} confBuf.FuncParams[0]:{1}", _1.ID, _1.FuncParams.get_Item(0));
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
			SelectByWeight._0024Uf((int num3) => (randomGroupInfo.BufRandomItemList.Count > num3) ? randomGroupInfo.BufRandomItemList.get_Item(num3).Value : (-1), num, (int num3) => m_owner._0024qsC()._0024Pfd(num3), list2);
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				list.Add(randomGroupInfo.BufRandomItemList.get_Item(list2.get_Item(num2)).Id);
			}
		}
		foreach (int item in list)
		{
			_0024EGC(item, _1, _1, _1, _1, _1, _1, _1, _1: false, null, _1);
		}
	}

	private void _0024cx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		ActorBufPack actorBufPack = _0024mgC(_1.ID) as ActorBufPack;
		ActorBufPack actorBufPack2 = _0024xW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) as ActorBufPack;
		if (actorBufPack != null && actorBufPack2 != null && actorBufPack != actorBufPack2 && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_OverlapBySrc && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_Overlap)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (m_bufList.Contains(item) && !_0024fx(item, _1: true))
				{
					_0024lx(item, _1: true);
					_0024Fx(item, _1: true);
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
				ActorBufBase actorBufBase = _0024xW(configDataActorBufInfo, Math.Min(actorBufPack2._0024xK(), configDataActorBufInfo.LevelMax), _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1);
				if (actorBufBase != null)
				{
					actorBufPack2._0024oP(actorBufBase);
				}
			}
			else
			{
				DebugUtility._0024rdb("childBufId not exists bufId" + item2);
			}
		}
	}

	private void _0024Cx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		if (!(_0024xW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) is ActorBufAura actorBufAura))
		{
			return;
		}
		List<BattleActorBase> list = actorBufAura._0024IK();
		foreach (BattleActorBase item in list)
		{
			item._0024EGC(actorBufAura._0024lK(), _1, _1, BufSrcType.AuraApply, (BattleActorChar)m_owner, _1, _1, actorBufAura, _1: false, null, _1);
		}
		actorBufAura._0024nK(list);
	}

	private void _0024dx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = true)
	{
		if (_0024xW(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1: false, _1) is ActorBufZoc actorBufZoc)
		{
			actorBufZoc._0024ZU();
		}
	}

	private void _0024Dx(ConfigDataActorBufInfo _1, int _1, int _1, BufSrcType _1, BattleActorChar _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach _1 = null, bool _1 = false, bool _1 = true)
	{
		int num = -1;
		ActorSign _2 = ActorSign.ActorSign_None;
		BattleActorChar battleActorChar = ((_1 != null) ? _1 : ((BattleActorChar)m_owner));
		bool flag = true;
		if (battleActorChar._0024UiC())
		{
			if (!battleActorChar._0024xiC(_1: true, out _2))
			{
				flag = false;
			}
		}
		else
		{
			_2 = battleActorChar._0024cFC();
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
			int num3 = m_env._0024Pfd(num2);
			num = _1.FuncParams.get_Item(2 * num3 + 1);
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
		if (configDataActorBufInfo != null)
		{
			_0024UW(configDataActorBufInfo, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
			return;
		}
		DebugUtility._0024rdb("AttachBufGodDemonBatch BufId conf error bufId：{0}", num);
	}

	protected List<ActorBufBase> _0024ex(BufDetachPeriod _1)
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

	private void _0024qPC(ActorBufBase _1)
	{
		_0024Ex(_1);
	}

	void IBattleActorBufContainer._0024fGC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qPC
		this._0024qPC(_1);
	}

	private void _0024QPC(int _1)
	{
		_0024gx(_1);
	}

	void IBattleActorBufContainer._0024FGC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QPC
		this._0024QPC(_1);
	}

	public void _0024gGC(ActorBufBase _1, int _1)
	{
		if (_1._0024VK() == BufFuncType.BufFuncType_Pack && _1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024gGC(item, _1);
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
				_0024Ex(_1);
				return;
			}
			_1 = num - 1;
		}
		_1._0024il(_1);
		m_env._0024lab(m_owner as BattleActorBase, _1);
	}

	protected void _0024Ex(ActorBufBase _1, bool _1 = false)
	{
		if ((m_bufList.Contains(_1) && _0024fx(_1, _1)) || !m_bufList.Contains(_1) || m_detachBufList.Contains(_1))
		{
			return;
		}
		m_detachBufList.Add(_1);
		_0024lx(_1, _1);
		m_detachBufList.Remove(_1);
		if (_1._0024zK() != null)
		{
			_0024Ex(_1._0024zK());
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
					_0024lx(item, _1);
					if (item._0024VK() == BufFuncType.BufFuncType_Aura && item is ActorBufAura actorBufAura)
					{
						_0024Px(actorBufAura);
					}
					_0024Fx(item, _1);
				}
			}
			_0024Fx(_1, _1);
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			if (_1 is ActorBufAura actorBufAura2)
			{
				_0024Px(actorBufAura2);
				_0024Fx(_1, _1);
			}
		}
		else if (_1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			if (_1 is ActorBufZoc actorBufZoc)
			{
				_0024Qx(actorBufZoc);
				_0024Fx(_1, _1);
			}
		}
		else
		{
			_0024Fx(_1, _1);
		}
	}

	private bool _0024fx(ActorBufBase _1, bool _1)
	{
		ActorBufBase actorBufBase = _1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		foreach (ActorBufReviveAfterDead item in _0024sgC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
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

	public void _0024rPC()
	{
		foreach (ActorBufReviveAfterDead item in _0024sgC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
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
			_0024Ex(item2.Key, item2.Value);
		}
	}

	private void _0024Fx(ActorBufBase _1, bool _1 = false)
	{
		_0024ax(_1);
		_1._0024LkC();
		m_env._0024Kab(m_owner as BattleActorBase, _1);
		if (_0024pl != null)
		{
			_0024pl(0);
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		_0024XW(battleActorChar, _1);
		_0024yW(battleActorChar, _1);
		LogicEventBufDetach logicEventBufDetach = new LogicEventBufDetach(_1, _1);
		_0024Ll._0024sFC(logicEventBufDetach);
		BattleEventBufDetach battleEventBufDetach = new BattleEventBufDetach(battleActorChar._0024AFC(), _1._0024wK());
		m_env._0024rfd(battleEventBufDetach);
		if (battleActorChar._0024GFC() is BattleTeamPlayer battleTeamPlayer && _1._0024wK() == 741086019)
		{
			string text = battleTeamPlayer._0024EIA();
			DebugUtility._0024qdb("DetachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}", battleActorChar._0024AFC(), _1._0024wK(), battleActorChar._0024SFC(), text);
		}
	}

	protected void _0024gx(int _1)
	{
		ActorBufBase actorBufBase = _0024mgC(_1);
		if (actorBufBase != null)
		{
			_0024Ex(actorBufBase);
		}
	}

	private int _0024RPC(BufCategory _1, int _1, bool _1)
	{
		return _0024hGC(new BufCategory[1] { _1 }, _1, _1);
	}

	int IBattleActorBufContainer._0024GGC(BufCategory _1, int _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RPC
		return this._0024RPC(_1, _1, _1);
	}

	public int _0024hGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false)
	{
		return _0024Gx(_1, _1, _1, _1, _1: false, null, _1);
	}

	public int _0024HGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1, bool _1, Func<ActorBufBase, bool> _1, bool _1 = false)
	{
		return _0024Gx(_1, _1, _1, _1, _1, _1, _1);
	}

	protected int _0024Gx(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null, bool _1 = false, Func<ActorBufBase, bool> _1 = null, bool _1 = false)
	{
		if (_1 == 0)
		{
			return 0;
		}
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((buf.Config.CanBeDispersed | _1) && buf._0024Dl(_1) && (_1 == null || buf._0024bl() == _1) && (_1 == null || _1(buf)) && (!_1 || buf._0024dKC()))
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
		ShuffleTools._0024Wf(m_env, list, out var _2);
		ActorBufPreventDisperseBufProcessWithBufLevel actorBufPreventDisperseBufProcessWithBufLevel = null;
		List<BufCategory> list2 = new List<BufCategory>();
		int num3 = 0;
		List<ActorBufPreventDisperseBufProcessWithBufLevel> list3 = null;
		if (_1)
		{
			foreach (ActorBufPreventDisperseBufProcessWithBufLevel item in _0024RW<ActorBufPreventDisperseBufProcessWithBufLevel>(BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel))
			{
				if (!item._0024yq(_1))
				{
					continue;
				}
				if (item._0024Mt())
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
					if (list4.Contains(item2) || _0024mgC(item2._0024wK()) == null)
					{
						continue;
					}
					bool flag = false;
					if (item2.Config.CanBePreventDisperse && list3 != null)
					{
						foreach (ActorBufPreventDisperseBufProcessWithBufLevel item3 in list3)
						{
							if (item3._0024yq(_1))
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
					else if (num3 > 0 && actorBufPreventDisperseBufProcessWithBufLevel._0024zkC() && item2.Config.CanBePreventDisperse && item2._0024dl(list2))
					{
						num3--;
						_0024gGC(actorBufPreventDisperseBufProcessWithBufLevel, 1);
					}
					else
					{
						list4.Add(item2);
						num2++;
						_0024Ex(item2);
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
				if (_0024mgC(item4._0024wK()) != null)
				{
					i++;
					num2++;
					_0024Ex(item4);
				}
			}
		}
		return num2;
	}

	public int _0024qGC(int _1, int _1, bool _1)
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_1);
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024rdb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", _1);
			return 0;
		}
		return _0024hGC(configDataBufCategorySetInfo.Categories, _1, _1);
	}

	public int _0024QGC(IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1 = null)
	{
		return _0024Gx(_1, _1, _1, _1, _1: true);
	}

	public int _0024iGC(IEnumerable<BufCategory> _1, int _1, int _1, int _1, int _1, int _1, int _1)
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
		ShuffleTools._0024Wf(m_env, list, out var _2);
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
					item._0024AKC(_1);
					break;
				case 1:
					item._0024AKC(-_1);
					break;
				}
				_0024OGC(item, _1: false);
			}
		}
		return num2;
	}

	public int _0024IGC(IEnumerable<BufCategory> _1, int _1, int _1)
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
		ShuffleTools._0024Wf(m_env, list, out var _2);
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

	public void _0024jGC(int _1, int _1, int _1)
	{
		ActorBufBase actorBufBase = _0024mgC(_1);
		if (actorBufBase != null)
		{
			_0024UW(actorBufBase.Config, _1, actorBufBase._0024Fl(), actorBufBase.SrcType, actorBufBase._0024bl(), actorBufBase._0024Bl(), actorBufBase._0024cl(), actorBufBase._0024Cl(), _1: false, null, _1: true);
		}
	}

	private List<BufCategory> _0024sPC()
	{
		List<BufCategory> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.IgnoreTargetCategories.Count == 0 || !buf._0024zkC())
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

	List<BufCategory> IBattleActorBufContainer._0024JGC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sPC
		return this._0024sPC();
	}

	private void _0024SPC(int _1)
	{
		int num = m_compBasicCommon._0024vMC();
		if (num != _1)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num);
			List<int> list = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list2 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			_0024KGC(BufSrcType.TalentPassiveSkill, list, list2);
			int? num2 = null;
			if (configDataPassiveSkillInfo2 != null)
			{
				num2 = _1;
			}
			m_compBasicCommon._0024BnC(num2);
		}
	}

	void IBattleActorBufContainer._0024kGC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SPC
		this._0024SPC(_1);
	}

	public void _0024KGC(BufSrcType _1, List<int> _1, List<int> _1)
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return;
		}
		List<int> list = _1.ListExcept(_1);
		List<int> list2 = _1.ListExcept(_1);
		foreach (int item in list)
		{
			ActorBufBase actorBufBase = battleActorChar._0024mgC(item);
			if (actorBufBase != null)
			{
				battleActorChar._0024fGC(actorBufBase);
			}
		}
		foreach (int item2 in list2)
		{
			battleActorChar._0024EGC(item2, 1, -1, _1, battleActorChar, null, null, null);
		}
	}

	private void _0024tPC(ActorBufBase _1)
	{
		if (_1 is IActorBufWithCountLimit actorBufWithCountLimit)
		{
			int num = actorBufWithCountLimit._0024xKC();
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
							actorBufBase._0024al()._0024fGC(actorBufBase);
							break;
						}
						num--;
					}
				}
			}
		}
		m_bufListAsSrcActor.Add(_1);
	}

	void IBattleActorBufContainer._0024lGC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tPC
		this._0024tPC(_1);
	}

	private void _0024TPC(ActorBufBase _1)
	{
		int num = m_bufListAsSrcActor.FindIndex((ActorBufBase actorBufBase) => actorBufBase._0024WK() == _1._0024WK() && actorBufBase._0024al()._0024AFC() == _1._0024al()._0024AFC());
		if (num >= 0)
		{
			m_bufListAsSrcActor.RemoveAt(num);
		}
	}

	void IBattleActorBufContainer._0024LGC(ActorBufBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TPC
		this._0024TPC(_1);
	}

	public void _0024mGC<T>(ref List<T> _1, Func<BattleGrid, BattleActorChar, bool> _1, bool _1, int _1) where T : IBattleGridWrapper, new()
	{
		foreach (ActorBufBase item in m_bufListAsSrcActor)
		{
			if (item._0024VK() == BufFuncType.BufFuncType_ExtraSkillRange && item is ActorBufExtraSkillRange actorBufExtraSkillRange && actorBufExtraSkillRange._0024zkC())
			{
				BattleActorChar battleActorChar = actorBufExtraSkillRange._0024al();
				if (battleActorChar != null && !battleActorChar._0024ojC())
				{
					actorBufExtraSkillRange._0024WO(ref _1, _1, _1, _1);
				}
			}
		}
	}

	public bool _0024MGC(HealInfo _1)
	{
		if (_0024TW(FightLogicFlag.FightLogicFlag_HealDisable) && !_0024hx())
		{
			_1.m_heal = 0;
			_1.m_showHeal = 0;
			_1.m_flag |= HealInfo.HealFlag.Immune;
			return true;
		}
		return false;
	}

	private bool _0024hx()
	{
		foreach (ActorBufBase item in _0024RW<ActorBufBase>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024zkC())
			{
				return true;
			}
		}
		foreach (ActorBufBase item2 in _0024RW<ActorBufBase>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024zkC())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024nGC(IBufProvider _1)
	{
		_0024CNC(_1);
		_0024ix(_1);
	}

	public void _0024NGC(BufSrcType _1, int _1)
	{
		List<IBufProvider> list = null;
		foreach (IBufProvider item in _0024ml)
		{
			if (item._0024KnC() == _1 && item is IGetIdentity getIdentity && getIdentity._0024Pcd() == _1)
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
			_0024dNC(item2);
		}
		foreach (IBufProvider item3 in list)
		{
			foreach (int item4 in item3._0024lnC())
			{
				ActorBufBase actorBufBase = _0024mgC(item4);
				if (actorBufBase != null && actorBufBase.SrcType == _1)
				{
					_0024Ex(actorBufBase);
				}
			}
		}
	}

	public void _0024oGC(IEnumerable<BufCategory> _1, int _1, int _1, bool _1, bool _1)
	{
		if (m_compBasicCtx._0024MFC() || _1 == 0)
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
			ShuffleTools._0024wf(m_env, list, out _2);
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
				_0024fqC(item, _1);
			}
			else
			{
				_0024gGC(item, _1);
			}
		}
	}

	public bool _0024OGC(ActorBufBase _1, bool _1)
	{
		if (_1 || _1._0024kl() || _1._0024Ol())
		{
			_0024kx(_1);
			_0024Ex(_1);
			return true;
		}
		return false;
	}

	public void _0024pGC()
	{
		if (OwnerChar._0024OsC()._0024ojC() && _0024Sl)
		{
			_0024Nx();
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

	public void _0024PGC()
	{
		_0024Sl = true;
	}

	private int _0024uPC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1)
	{
		ShuffleTools._0024wf(m_env, _1._0024PgC(), out var _2);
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
			_0024EGC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, _1: true);
			if (_1 != null && _1.Count > 0)
			{
				foreach (BattleActorBase item2 in _1)
				{
					item2._0024EGC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, _1: true);
				}
			}
			if (item.Config.CanBeDispersed)
			{
				_1._0024fGC(item);
			}
			num2++;
			if (num2 >= num)
			{
				break;
			}
		}
		return num2;
	}

	int IBattleActorBufContainer._0024rGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1, List<BattleActorBase> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uPC
		return this._0024uPC(_1, _1, _1, _1);
	}

	private void _0024UPC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		ShuffleTools._0024wf(m_env, _1._0024PgC(), out var _2);
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (item.Config.CanSteal && item._0024Dl(_1))
			{
				if (item._0024bl() == null)
				{
					_0024EGC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null);
				}
				else
				{
					_0024EGC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl());
				}
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
	}

	void IBattleActorBufContainer._0024RGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UPC
		this._0024UPC(_1, _1, _1);
	}

	private int _0024vPC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		ShuffleTools._0024wf(m_env, _1._0024PgC(), out var _2);
		int num = ((_1 > 0) ? _1 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in _2)
		{
			if (item.Config.CanSteal && item._0024Dl(_1))
			{
				_0024EGC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null, _1: true);
				if (item.Config.CanBeDispersed)
				{
					_1._0024fGC(item);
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

	int IBattleActorBufContainer._0024sGC(BattleActorBase _1, IEnumerable<BufCategory> _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vPC
		return this._0024vPC(_1, _1, _1);
	}

	public void _0024SGC()
	{
		_0024tGC(null);
	}

	public void _0024tGC(IEnumerable<int> _1)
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
				_0024Ex(item);
			}
		}
	}

	public void _0024TGC()
	{
		foreach (ActorBufBase item in m_bufList.ToList())
		{
			if (item.Config.CanBeDispersed)
			{
				_0024Ex(item);
			}
		}
	}

	public bool _0024VPC()
	{
		if (_0024sl)
		{
			_0024Hx();
		}
		return _0024Ql;
	}

	public bool _0024wPC()
	{
		return _0024TW(FightLogicFlag.FightLogicFlag_QingKungDisable);
	}

	public bool _0024WPC()
	{
		if (_0024sl)
		{
			_0024Hx();
		}
		return _0024ql;
	}

	public bool _0024UGC()
	{
		if (_0024sl)
		{
			_0024Hx();
		}
		return _0024rl;
	}

	public bool _0024xPC()
	{
		if (_0024sl)
		{
			_0024Hx();
		}
		return _0024Rl;
	}

	private void _0024Hx()
	{
		_0024ql = _0024TW(FightLogicFlag.FightLogicFlag_Jump) && (!_0024TW(FightLogicFlag.FightLogicFlag_JumpDisable) || _0024TW(FightLogicFlag.FightLogicFlag_IgnoreJumpDisable));
		_0024rl = _0024TW(FightLogicFlag.FightLogicFlag_MoveRapid);
		_0024Ql = _0024TW(FightLogicFlag.FightLogicFlag_QingKung) && !_0024TW(FightLogicFlag.FightLogicFlag_QingKungDisable);
		_0024Rl = _0024TW(FightLogicFlag.FightLogicFlag_MoveThroughMoreEnemys);
		_0024sl = false;
	}

	public void _0024CNC(IBufProvider _1)
	{
		if (!_0024ml.Contains(_1))
		{
			_0024ml.Add(_1);
		}
	}

	public void _0024dNC(IBufProvider _1)
	{
		if (_0024ml.Contains(_1))
		{
			_0024ml.Remove(_1);
		}
	}

	public void _0024XPC()
	{
		foreach (IBufProvider item in _0024ml)
		{
			_0024ix(item);
		}
		m_env._0024Cab();
		m_env._0024ked();
	}

	protected void _0024ix(IBufProvider _1)
	{
		if (_1._0024KnC() == BufSrcType.SkillSelf)
		{
			foreach (ActorSkillBase item in (_1 as IBattleActorCompBufProviderPostiveSkill)._0024QqC())
			{
				foreach (int item2 in item._0024lnC())
				{
					_0024EGC(item2, 1, -1, _1._0024KnC(), (BattleActorChar)m_owner, item, null, null);
				}
			}
			return;
		}
		if (_1._0024KnC() == BufSrcType.PassiveSkill)
		{
			foreach (ActorPassiveSkill item3 in (_1 as IBattleActorCompBufProviderPassiveSkill)._0024qqC())
			{
				foreach (int item4 in item3._0024lnC())
				{
					_0024EGC(item4, 1, -1, _1._0024KnC(), (BattleActorChar)m_owner, null, item3, null);
				}
			}
			return;
		}
		if (_1._0024KnC() == BufSrcType.TalentPassiveSkill)
		{
			foreach (int item5 in _1._0024lnC())
			{
				IBattleActorCompTalent battleActorCompTalent = _1 as IBattleActorCompTalent;
				_0024EGC(item5, 1, -1, _1._0024KnC(), (BattleActorChar)m_owner, null, battleActorCompTalent._0024fIC(), null);
			}
			return;
		}
		foreach (int item6 in _1._0024lnC())
		{
			_0024EGC(item6, 1, -1, _1._0024KnC(), (BattleActorChar)m_owner, null, null, null);
		}
	}

	public bool _0024yPC()
	{
		if (_0024TW(FightLogicFlag.FightLogicFlag_MoveDisable))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_MoveDisableSP))
		{
			return true;
		}
		if (_0024BGC(true, true))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024YPC()
	{
		if (_0024BGC(true, true))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024zPC()
	{
		if (_0024BGC(false, true))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024vGC()
	{
		if (_0024BGC(false, true))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024VGC()
	{
		if (_0024TW(FightLogicFlag.FightLogicFlag_Weak))
		{
			return true;
		}
		return false;
	}

	public bool _0024wGC(BattleActorBase _1)
	{
		if (_0024WGC(_1))
		{
			return true;
		}
		if (_0024TW(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
		{
			return false;
		}
		List<BufCategory> list = _1?._0024JGC();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(FightLogicFlag.FightLogicFlag_ImmuneEnemySelect, _1: true, list))
			{
				RepeatedField<int> fightLogicFlagParams = buf.Config.FightLogicFlagParams;
				if (fightLogicFlagParams == null || fightLogicFlagParams.Count != 1 || _1 == null || !_1._0024AhC((BufCategory)fightLogicFlagParams.get_Item(0)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024WGC(BattleActorBase _1)
	{
		if (_1 != null && m_compBasicCtx._0024AFC() == _1._0024AFC())
		{
			return false;
		}
		return _0024TW(FightLogicFlag.FightLogicFlag_ImmuneSkillAndBufSelect);
	}

	public bool _0024xGC(BattleActorBase _1, bool _1 = false)
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (_1)
		{
			DebugUtility._0024rdb("CanSelectEnemy targetId={0} owner={1} start", _1._0024AFC(), battleActorBase._0024AFC());
		}
		if (_1._0024wGC(battleActorBase))
		{
			if (_1)
			{
				DebugUtility._0024rdb("CanSelectEnemy targetId={0} IsImmuneEnemySelect", _1._0024AFC());
			}
			return false;
		}
		foreach (ActorBufImmuneSelectSrcActor item in _0024RW<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (!item._0024zkC())
			{
				continue;
			}
			if (_1)
			{
				DebugUtility._0024rdb("CanSelectEnemy targetId={0} ImmuneSelectSrcActor bufId={0}", _1._0024AFC(), item._0024wK());
			}
			if (item._0024bl() == _1 && !_1._0024bGC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
			{
				if (_1)
				{
					DebugUtility._0024rdb("CanSelectEnemy targetId={0} HasBufWithFightLogicFlag BanImmuneSelect", _1._0024AFC());
				}
				return false;
			}
		}
		if (!_0024Ix(battleActorBase, _1, _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024Ix(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<ActorBufBase> list2 = _0024SW(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (list2.Count > 0)
		{
			foreach (ActorBufBase item2 in list2)
			{
				if (item2._0024zkC())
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
						DebugUtility._0024rdb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectSrcActor bufId={0}", _1._0024AFC(), item2._0024wK());
					}
				}
			}
		}
		List<BattleActorChar> list3 = m_env._0024qUC();
		List<ActorBufBase> list4 = _0024SW(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (list4.Count > 0)
		{
			foreach (ActorBufBase item3 in list4)
			{
				if (!item3._0024zkC() || item3.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int num = item3.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item4 in list3)
				{
					if (ActorBufTargetFilter._0024vT(_1, item4, num, item3))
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
					DebugUtility._0024rdb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectWithParam bufId={0}", _1._0024AFC(), item3._0024wK());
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
				else if (item5._0024MFC() || item5._0024ojC())
				{
					list5.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024hyA(item5, _1))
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
				DebugUtility._0024rdb("CheckSelectForOnlySelectTarget targetId={0} false", _1._0024AFC());
			}
			return false;
		}
		return true;
	}

	private bool _0024jx(BattleActorGroundBuf _1)
	{
		return _1._0024dGC(138, 1, false, false);
	}

	public bool _0024XGC(BattleActorBase _1)
	{
		if (_0024TW(FightLogicFlag.FightLogicFlag_IngoreFogGrid))
		{
			return true;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024TFC()._0024OH();
		bool flag = true;
		if (battleActorGroundBuf == null)
		{
			flag = false;
		}
		else if (!_0024jx(battleActorGroundBuf))
		{
			flag = false;
		}
		if (!flag)
		{
			return true;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		BattleActorGroundBuf battleActorGroundBuf2 = battleActorBase._0024TFC()._0024OH();
		bool flag2 = true;
		if (battleActorGroundBuf2 == null)
		{
			flag2 = false;
		}
		else if (!_0024jx(battleActorGroundBuf2))
		{
			flag2 = false;
		}
		if (!BattleTeamTypeRelationship._0024hyA(_1, battleActorBase))
		{
			if (BattleTeamTypeRelationship._0024hyA(battleActorGroundBuf, _1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024hyA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		if (BattleTeamTypeRelationship._0024hyA(_1, battleActorBase))
		{
			if (!BattleTeamTypeRelationship._0024hyA(battleActorGroundBuf, _1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024hyA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public void _0024chC()
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return;
		}
		foreach (ActorBufAttachBuf4SelfByPosChange item in _0024RW<ActorBufAttachBuf4SelfByPosChange>(BufFuncType.BufFuncType_AttachBuf4SelfByPosChange))
		{
			if (item != null && battleActorBase._0024SFC() != item._0024bk())
			{
				item._0024tkC();
			}
		}
	}

	public bool _0024AhC(BufCategory _1)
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

	public bool _0024bhC(BufCategory _1)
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

	public int _0024BhC(BufCategory _1)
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

	public void _0024ngC()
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
					listUsePool = _0024nx();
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
			_0024OGC(item, _1: true);
		}
		listUsePool._0024if();
	}

	public void _0024NgC()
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
					listUsePool = _0024nx();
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
			_0024OGC(item, _1: true);
		}
		listUsePool._0024if();
	}

	public void _0024ogC()
	{
		foreach (ActorBufBase item in _0024Jx(BufSrcType.BattleAssist))
		{
			_0024Ex(item);
		}
		List<IBufProvider> list = null;
		foreach (IBufProvider item2 in _0024ml)
		{
			if (item2._0024KnC() == BufSrcType.BattleAssist)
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
			_0024dNC(item3);
		}
	}

	public void _0024OgC()
	{
		List<IBufProvider> list = m_env._0024Med(m_owner as BattleActorChar);
		foreach (IBufProvider item in list)
		{
			_0024CNC(item);
		}
		foreach (IBufProvider item2 in list)
		{
			_0024ix(item2);
		}
	}

	public List<ActorBufBase> _0024Jx(BufSrcType _1)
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

	protected void _0024kx(ActorBufBase _1)
	{
		_0024Kx(_1);
		if (_1._0024VK() != BufFuncType.BufFuncType_Pack || !(_1 is ActorBufPack actorBufPack))
		{
			return;
		}
		foreach (ActorBufBase item in actorBufPack._0024pP())
		{
			_0024Kx(item);
		}
	}

	private void _0024Kx(ActorBufBase _1)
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
				_0024EGC(item, 1, -1, BufSrcType.BuffApply, m_owner as BattleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = _1.Config.DetachActionParam.get_Item(0);
			m_compBasicCtx._0024oFC(num);
			m_owner._0024qsC()._0024qab(m_owner as BattleActorChar, num);
			m_owner._0024qsC()._0024ked();
			break;
		}
		}
	}

	protected void _0024lx(ActorBufBase _1, bool _1)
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
				_0024EGC(item, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = _1.Config.AllDetachActionParam.get_Item(0);
			m_compBasicCtx._0024oFC(num);
			m_owner._0024qsC()._0024qab(m_owner as BattleActorChar, num);
			m_owner._0024qsC()._0024ked();
			break;
		}
		}
	}

	private int _0024Lx(int _1)
	{
		return m_compBasicCtx._0024GFC()._0024TiA(_1);
	}

	private void _0024mx(int _1, int _1 = 1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024GFC();
		battleTeamBase._0024uiA(_1, _1);
		foreach (BattleActorBase item in battleTeamBase._0024JHA())
		{
			if (item._0024AFC() != m_compBasicCtx._0024AFC())
			{
				item._0024jGC(_1, _1, battleTeamBase._0024TiA(_1));
			}
		}
	}

	private bool _0024ZPC(int _1)
	{
		return (_0024Mx() & (1 << _1)) != 0;
	}

	bool IPropertiesProvider._0024enC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZPC
		return this._0024ZPC(_1);
	}

	private bool _0024aqC(PropertiesId _1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024EnC(_1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024EnC(PropertiesId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aqC
		return this._0024aqC(_1);
	}

	private int _0024AqC()
	{
		return _0024Mx();
	}

	int IPropertiesProvider._0024fnC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AqC
		return this._0024AqC();
	}

	private int _0024Mx()
	{
		if (!_0024nl)
		{
			return _0024Ml;
		}
		int num = 0;
		foreach (ActorBufBase buf in m_bufList)
		{
			num |= ((IPropertiesProvider)buf)._0024fnC();
		}
		_0024Ml = num;
		_0024nl = false;
		return num;
	}

	private bool _0024bqC(PropertiesId _1, out Fix64 _1)
	{
		bool result = false;
		Dictionary<int, Fix64> dictionary = null;
		Dictionary<int, ActorBufPropertiesModifyCombatByOtherCharacterProperties> dictionary2 = null;
		_1 = Fix64.Zero;
		foreach (ActorBufBase buf in m_bufList)
		{
			Fix64 _2;
			if (buf is ActorBufPropertiesModifyCombatByOtherCharacterProperties actorBufPropertiesModifyCombatByOtherCharacterProperties && actorBufPropertiesModifyCombatByOtherCharacterProperties._0024EQ())
			{
				if (actorBufPropertiesModifyCombatByOtherCharacterProperties._0024DQ(_1, out _2))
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
			else if (((IPropertiesProvider)buf)._0024FnC(_1, out _2))
			{
				_1 += _2;
				result = true;
			}
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Fix64> item in dictionary)
			{
				_1 += dictionary2.get_Item(item.Key)._0024eQ(item.Value);
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024FnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bqC
		return this._0024bqC(_1, out _1);
	}

	private bool _0024BqC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MaxValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024gnC(_1, out Fix64 _2))
			{
				_1 = Formula._0024QF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024gnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BqC
		return this._0024BqC(_1, out _1);
	}

	private bool _0024cqC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.MinValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024GnC(_1, out Fix64 _2))
			{
				_1 = Formula._0024qF(_1, _2);
				flag = true;
			}
		}
		_1 = (flag ? _1 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024GnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cqC
		return this._0024cqC(_1, out _1);
	}

	private bool _0024CqC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024hnC(_1, out Fix64 _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024hnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CqC
		return this._0024CqC(_1, out _1);
	}

	private bool _0024dqC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024HnC(_1, out Fix64 _2))
			{
				_1 *= _2;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024HnC(PropertiesId _1, out Fix64 _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dqC
		return this._0024dqC(_1, out _1);
	}

	private void _0024DqC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty += _1;
	}

	void IPropertiesProvider._0024inC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DqC
		this._0024DqC(_1);
	}

	private void _0024eqC(Action<int> _1)
	{
		EventOnPropertiesGroupDirty -= _1;
	}

	void IPropertiesProvider._0024InC(Action<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eqC
		this._0024eqC(_1);
	}

	public int _0024EqC()
	{
		if (_0024Pl <= 0)
		{
			_0024Pl = 1;
		}
		return _0024Pl++;
	}

	public void _0024fqC(ActorBufBase _1, int _1)
	{
		if (_1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024fqC(item, _1);
			}
		}
		_1._0024AL(_1);
		m_env._0024lab(m_owner as BattleActorBase, _1);
	}

	private List<BattleGrid> _0024FqC()
	{
		if (m_compMap._0024jeC() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleGrid battleGrid = battleActorBase._0024SFC();
		IBattleActorEnv battleActorEnv = m_owner._0024qsC();
		foreach (ActorBufExtraFogVisualFieldRange item in _0024RW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (!item._0024zkC())
			{
				continue;
			}
			SkillFormType skillFormType = item._0024qO();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024by(battleActorEnv, battleGrid, skillFormType);
			List<BattleGrid> list = new List<BattleGrid>();
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
			listUsePool._0024if();
			return list;
		}
		return EnumerableEmptyRefs.EmptyGridLst;
	}

	List<BattleGrid> IBattleActorCompBufContainer._0024pqC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FqC
		return this._0024FqC();
	}

	private bool _0024gqC()
	{
		if (m_compMap._0024jeC() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return false;
		}
		foreach (ActorBufExtraFogVisualFieldRange item in _0024RW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (item._0024zkC())
			{
				return true;
			}
		}
		return false;
	}

	bool IBattleActorCompBufContainer._0024PqC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gqC
		return this._0024gqC();
	}

	protected ListUsePool<ActorBufBase> _0024nx(int _1 = 1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		return _0024tl._0024Jf(_1);
	}

	public ActorBufBase _0024xgC(ActorBufCreateAreaBySelfLocation _1)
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

	public void _0024XgC(ActorBufCreateAreaBySelfLocation _1)
	{
		foreach (ActorBufBase item in new List<ActorBufBase>(m_bufAreaApplys))
		{
			if (item._0024Cl() == _1)
			{
				_0024Ex(item);
			}
		}
	}

	private void _0024Nx()
	{
		_0024Tl = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in _0024RgC<ActorBufCreateAreaBySelfLocation>(BufFuncType.BufFuncType_CreateAreaBySelfLocation))
			{
				_0024Ex(item, _1: true);
			}
		}
		finally
		{
			_0024Tl = false;
		}
	}

	public IEnumerable<ActorBufBase> _0024wgC()
	{
		return m_bufAuras;
	}

	public IEnumerable<ActorBufBase> _0024WgC()
	{
		return m_bufAuraApplys;
	}

	public ActorBufBase _0024ox(int _1)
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

	private ActorBufBase _0024Ox(int _1, BattleActorChar _1)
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

	private ActorBufBase _0024GqC(ActorBufAura _1)
	{
		if (!_0024YGC())
		{
			return null;
		}
		return _0024Ox(_1._0024lK(), _1._0024al());
	}

	ActorBufBase IBattleActorBufContainer._0024ygC(ActorBufAura _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GqC
		return this._0024GqC(_1);
	}

	public IEnumerable<ActorBufBase> _0024YgC()
	{
		return m_bufZocs;
	}

	public bool _0024yGC()
	{
		return m_bufAuras.Count > 0;
	}

	public bool _0024YGC()
	{
		return m_bufAuraApplys.Count > 0;
	}

	private List<BattleActorBase> _0024px(ActorBufAura _1)
	{
		if (!_1._0024zkC())
		{
			return EnumerableEmptyRefs.EmptyActorList;
		}
		return _1._0024IK();
	}

	public void _0024ZGC()
	{
		foreach (ActorBufAura item in _0024wgC() as List<ActorBufBase>)
		{
			if (item == null)
			{
				continue;
			}
			item._0024iK();
			List<BattleActorBase> list = item._0024NK();
			List<BattleActorBase> list2 = _0024px(item);
			foreach (BattleActorBase item2 in list)
			{
				if (item2._0024MFC() || list2.Contains(item2))
				{
					continue;
				}
				_0024ul.Clear();
				_0024ul.AddRange(item2._0024WgC());
				foreach (ActorBufBase item3 in _0024ul)
				{
					if (item3 != null && item3._0024Cl() == item)
					{
						item2._0024fGC(item3);
					}
				}
			}
			foreach (BattleActorBase item4 in list2)
			{
				if (item4._0024ygC(item) == null)
				{
					item4._0024EGC(item._0024lK(), 1, -1, BufSrcType.AuraApply, (BattleActorChar)m_owner, null, null, item);
				}
			}
			item._0024nK(list2);
		}
		_0024ul.Clear();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && buf._0024Cl()._0024al() != null && (buf._0024Cl()._0024al()._0024MFC() || buf._0024Cl()._0024al()._0024ojC()))
			{
				_0024ul.Add(buf);
			}
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && !buf._0024Cl()._0024zkC())
			{
				_0024ul.Add(buf);
			}
		}
		foreach (ActorBufBase item5 in _0024ul)
		{
			_0024Ex(item5);
		}
		_0024ul.Clear();
	}

	public bool _0024ahC()
	{
		IEnumerable<ActorBufBase> enumerable = _0024wgC();
		bool flag = false;
		foreach (ActorBufAura item in enumerable)
		{
			flag |= _0024Px(item);
		}
		return flag;
	}

	private bool _0024Px(ActorBufAura _1)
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
				foreach (ActorBufBase item2 in new List<ActorBufBase>(item._0024WgC()))
				{
					if (item2._0024Cl() == _1)
					{
						item._0024fGC(item2);
						result = true;
					}
				}
			}
		}
		return result;
	}

	public bool _0024zgC()
	{
		return m_bufZocs.Count > 0;
	}

	public void _0024ZgC(bool _1 = true)
	{
		if (_1)
		{
			_0024qx();
		}
		foreach (ActorBufZoc item in _0024YgC())
		{
			item?._0024ZU();
		}
	}

	private void _0024qx()
	{
		foreach (ActorBufZoc item in _0024YgC())
		{
			_0024Qx(item);
		}
	}

	private void _0024Qx(ActorBufZoc _1)
	{
		foreach (BattleGrid item in _1._0024YU())
		{
			foreach (ZocInfo item2 in item._0024TH())
			{
				if (item2.m_zocSrcBuf == _1)
				{
					item._0024UH(item2);
					break;
				}
			}
		}
		_1._0024zU();
	}

	public void _0024hqC(BattleEvent _1)
	{
		if (_1._0024GYA() != BattleEventType.BattleEventType_ActorShareHp)
		{
			return;
		}
		BattleEventActorShareHp battleEventActorShareHp = _1 as BattleEventActorShareHp;
		foreach (ActorBufActorShareHp item in _0024RW<ActorBufActorShareHp>(BufFuncType.BufFuncType_ActorShareHp))
		{
			item._0024FJ(battleEventActorShareHp.DamageInfo, battleEventActorShareHp.HealInfo);
		}
	}

	public Grid2D? _0024HqC()
	{
		List<ActorBufCanGuardAttack> list = _0024RW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
		if (list.Count == 0)
		{
			return null;
		}
		return list.get_Item(0)._0024rL();
	}

	public List<BattleGrid> _0024iqC()
	{
		List<ActorBufCanGuardAttack> list = _0024RW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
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
			foreach (BattleGrid item2 in item._0024RKC())
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	public void _0024IqC()
	{
		foreach (ActorBufCanGuardAttack item in _0024RW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack))
		{
			_0024gx(item._0024wK());
		}
	}
}
