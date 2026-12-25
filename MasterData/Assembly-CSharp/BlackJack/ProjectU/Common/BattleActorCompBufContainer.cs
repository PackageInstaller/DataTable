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

public class BattleActorCompBufContainer(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompBufContainer, IBattleActorComp, ICommonActorComp, IBattleActorBufContainer, ICommonActorCompBufContainer, IPropertiesProvider
{
	private static readonly List<BufFuncType> _0024Ll = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_RankUpBuf2OtherBufImm,
		BufFuncType.BufFuncType_RankUpBuf2OtherBufWhenAttachBuf
	};

	private IBattleActorCompEventPipe _0024ml;

	protected ICommonActorCompBasic m_compBasicCommon;

	private List<IBufProvider> _0024Ml = new List<IBufProvider>();

	protected List<ActorBufBase> m_bufList = new List<ActorBufBase>();

	private Dictionary<int, int> _0024fu;

	private int _0024Fu = -1;

	private int _0024nl;

	private bool _0024Nl = true;

	private readonly List<ActorBufBase> _0024ol = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufListAsSrcActor = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufSignChanges = new List<ActorBufBase>();

	private int _0024Ol;

	protected List<ActorBufBase> m_detachBufList = new List<ActorBufBase>();

	private List<KeyValuePair<ActorBufBase, bool>> _0024pl;

	[CompilerGenerated]
	private Action<int> _0024Pl;

	private int _0024AvA = -1;

	private int _0024ql;

	private bool _0024Ql;

	private bool _0024rl;

	private bool _0024Rl;

	private bool _0024sl;

	private bool _0024Sl;

	private bool _0024tl;

	private readonly ListPool<ActorBufBase> _0024Tl = new ListPool<ActorBufBase>();

	protected List<ActorBufBase> m_bufAreaApplys = new List<ActorBufBase>();

	private bool _0024ul;

	protected List<ActorBufBase> m_bufAuras = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufAuraApplys = new List<ActorBufBase>();

	protected List<ActorBufBase> m_bufZocs = new List<ActorBufBase>();

	private List<ActorBufBase> _0024Ul = new List<ActorBufBase>();

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public event Action<int> EventOnPropertiesGroupDirty
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Pl;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Pl;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		OwnerChar._0024qtC()._0024upC(this);
		_0024ml = OwnerChar._0024ptC();
		m_compBasicCommon = OwnerChar._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024Sl = true;
		return true;
	}

	public ActorBufBase _0024ihC(int p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024wK() == p1)
			{
				return buf;
			}
		}
		return null;
	}

	public ActorBufBase _0024IhC(int p1, BattleActorChar p2)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024wK() == p1 && p2 == buf._0024bl())
			{
				return buf;
			}
		}
		return null;
	}

	public ActorBufBase _0024lhC(int p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024WK() == p1)
			{
				return buf;
			}
		}
		return null;
	}

	private List<ActorBufBase> _0024jQC()
	{
		return m_bufList;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024LhC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jQC
		return this._0024jQC();
	}

	private List<ActorBufBase> _0024JQC()
	{
		return _0024ol;
	}

	List<ActorBufBase> IBattleActorBufContainer._0024mhC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JQC
		return this._0024JQC();
	}

	public List<ActorBufBase> _0024MhC()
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

	private IEnumerable<ActorBufBase> _0024kQC()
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

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024nhC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kQC
		return this._0024kQC();
	}

	public void _0024phC(BufFuncType p1, bool p2 = false)
	{
		List<ActorBufTriggerable> list = _0024tW<ActorBufTriggerable>(p1);
		if (p2 && list.Count > 1)
		{
			for (int num = list.Count - 1; num >= 0; num--)
			{
				ActorBufTriggerable actorBufTriggerable = list.get_Item(num);
				if (actorBufTriggerable == null || !actorBufTriggerable._0024QNC())
				{
					list.RemoveAt(num);
				}
			}
		}
		foreach (ActorBufTriggerable item in list)
		{
			item?._0024QlC();
		}
	}

	private List<ActorBufBase> _0024KQC(BufFuncType p1)
	{
		return _0024tW<ActorBufBase>(p1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024NhC(BufFuncType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KQC
		return this._0024KQC(p1);
	}

	public List<T> _0024NhC<T>(BufFuncType p1) where T : ActorBufBase
	{
		return _0024tW<T>(p1);
	}

	public IEnumerable<T> _0024ohC<T>(BufFuncType p1) where T : ActorBufBase
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024VK() == p1)
			{
				yield return buf as T;
			}
		}
	}

	public bool _0024lQC()
	{
		return _0024Ol > 0;
	}

	public int _0024OhC()
	{
		using (IEnumerator<ActorBufAttachBufBySuccessiveSkillAfterCastSkill> enumerator = _0024ohC<ActorBufAttachBufBySuccessiveSkillAfterCastSkill>(BufFuncType.BufFuncType_AttachBufBySuccessiveSkillAfterCastSkill).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current._0024qk();
			}
		}
		return 0;
	}

	private List<T> _0024tW<T>(BufFuncType p1) where T : ActorBufBase
	{
		List<T> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024VK() == p1)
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

	private List<ActorBufBase> _0024LQC(List<BufFuncType> p1)
	{
		return _0024TW(p1);
	}

	List<ActorBufBase> IBattleActorBufContainer._0024PhC(List<BufFuncType> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LQC
		return this._0024LQC(p1);
	}

	private IEnumerable<ActorBufBase> _0024mQC(List<BufFuncType> p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (p1.ContainsForBufFuncType(buf._0024VK()))
			{
				yield return buf;
			}
		}
	}

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024qhC(List<BufFuncType> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mQC
		return this._0024mQC(p1);
	}

	private List<ActorBufBase> _0024TW(List<BufFuncType> p1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (p1.ContainsForBufFuncType(buf._0024VK()))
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

	private IEnumerable<ActorBufBase> _0024MQC(BufCategory p1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(p1))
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

	IEnumerable<ActorBufBase> IBattleActorBufContainer._0024QhC(BufCategory p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MQC
		return this._0024MQC(p1);
	}

	public IEnumerable<ActorBufBase> _0024RhC(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		return _0024uW(p1, p2, p3);
	}

	public bool _0024jbd(int p1, bool p2, out bool p3)
	{
		int num = int.MaxValue;
		p3 = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(FightLogicFlag.FightLogicFlag_ImmuneDamageAfterAttackCountEachTurn))
			{
				RepeatedField<int> fightLogicFlagParams = buf.Config.FightLogicFlagParams;
				if (fightLogicFlagParams != null && fightLogicFlagParams.Count == 1 && fightLogicFlagParams.get_Item(0) > 0)
				{
					p3 = true;
					num = Math.Min(num, fightLogicFlagParams.get_Item(0));
				}
			}
		}
		if (!p3)
		{
			return false;
		}
		int num2 = m_env._0024jad();
		int value = 0;
		if (_0024Fu == num2 && _0024fu != null)
		{
			_0024fu.TryGetValue(p1, out value);
		}
		if (p2)
		{
			if (_0024fu == null)
			{
				_0024fu = new Dictionary<int, int>();
			}
			if (_0024Fu != num2)
			{
				_0024fu.Clear();
				_0024Fu = num2;
			}
			_0024fu.set_Item(p1, (value < int.MaxValue) ? (value + 1) : value);
		}
		return value >= num;
	}

	public bool _0024whC()
	{
		return m_bufSignChanges.Count > 0;
	}

	public List<ActorBufBase> _0024WhC()
	{
		return m_bufSignChanges;
	}

	private List<ActorBufBase> _0024uW(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(p1, p2, p3))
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

	private List<ActorBufBase> _0024nQC(int p1, List<ActorBufBase> p2)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((1 << (int)buf.Config.ActiveBattleStageType) & p1) == 0)
			{
				continue;
			}
			if (list == null)
			{
				if (p2 == null)
				{
					list = new List<ActorBufBase>();
				}
				else
				{
					p2.Clear();
					list = p2;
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

	List<ActorBufBase> IBattleActorBufContainer._0024rhC(int p1, List<ActorBufBase> p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nQC
		return this._0024nQC(p1, p2);
	}

	private List<ActorBufBase> _0024UW(Predicate<ActorBufBase> p1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (p1(buf))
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

	private bool _0024NQC(FightLogicFlag p1, bool p2)
	{
		return _0024vW(p1, p2);
	}

	bool IBattleActorBufContainer._0024xhC(FightLogicFlag p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NQC
		return this._0024NQC(p1, p2);
	}

	protected bool _0024vW(FightLogicFlag p1, bool p2 = true, List<BufCategory> p3 = null)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(p1, p2, p3))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024XhC(bool p1, bool p2 = true)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024vl(p1, p2))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024yhC(FightLogicFlag p1, List<int> p2, bool p3 = true)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Vl(p1, p2, p3))
			{
				return true;
			}
		}
		return false;
	}

	public void _0024YhC(BufDetachPeriod p1)
	{
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.DetachPeriod == p1)
			{
				if (listUsePool == null)
				{
					listUsePool = _0024Px();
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
				_0024hx(item);
			}
		}
		listUsePool._0024if();
	}

	private bool _0024oQC(int p1, int p2, bool p3, bool p4)
	{
		int num = 0;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p1);
		if (configDataBufCategorySetInfo == null)
		{
			return false;
		}
		foreach (ActorBufBase buf in m_bufList)
		{
			if (!p3 || buf.Config.Visible != BuffShowType.BuffShowType_Hide)
			{
				if (buf.Config.ContainsBufCategorySet(p1, configDataBufCategorySetInfo) && (!p4 || buf._0024WlC()))
				{
					num++;
				}
				if (num >= p2)
				{
					return true;
				}
			}
		}
		return false;
	}

	bool IBattleActorBufContainer._0024zhC(int p1, int p2, bool p3, bool p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oQC
		return this._0024oQC(p1, p2, p3, p4);
	}

	public int _0024ZhC(int p1, bool p2 = false)
	{
		int num = 0;
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p1);
		if (configDataBufCategorySetInfo == null)
		{
			return num;
		}
		foreach (ActorBufBase buf in m_bufList)
		{
			if (p2 && buf.Config.Visible == BuffShowType.BuffShowType_Hide)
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

	public ActorBufExtraMove _0024aHC()
	{
		if (!(m_owner is IBattleActorCharCompOwner battleActorCharCompOwner))
		{
			return null;
		}
		int num = 0;
		ActorBufExtraMove result = null;
		foreach (ActorBufExtraMove item in _0024tW<ActorBufExtraMove>(BufFuncType.BufFuncType_ExtraMove))
		{
			if (!item._0024QNC())
			{
				continue;
			}
			if (item.Config.FuncParams.get_Item(0) == -1)
			{
				int num2 = battleActorCharCompOwner._0024KtC()._0024vJC();
				if (num2 > num)
				{
					num = num2;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -2)
			{
				int num3 = battleActorCharCompOwner._0024KtC()._0024cQC();
				if (num3 > num)
				{
					num = num3;
					result = item;
				}
			}
			else if (item.Config.FuncParams.get_Item(0) == -3)
			{
				int num4 = battleActorCharCompOwner._0024KtC()._0024YJC() * 1000;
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

	public void _0024AHC(int p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true, bool p12 = true)
	{
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1);
		if (configDataActorBufInfo != null)
		{
			_0024wW(configDataActorBufInfo, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11: false, p11);
			return;
		}
		DebugUtility._0024WDb("BufId conf error bufId：{0}", p1);
	}

	private bool _0024VW(int p1, int p2)
	{
		if (p1 < 0 && p2 >= 0)
		{
			return true;
		}
		if (p2 < 0)
		{
			return false;
		}
		return p1 >= p2;
	}

	private void _0024wW(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = false, bool p12 = true)
	{
		_0024WW(p1, p2, p3, p5, p6, p7, p8, p12);
		if (p1.FuncType == BufFuncType.BufFuncType_Batch)
		{
			_0024Cx(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p12);
		}
		else if (p1.FuncType == BufFuncType.BufFuncType_BatchRandom)
		{
			_0024dx(p1, p2, p3, p4, p5, p6, p7, p8, p12);
		}
		else if (p1.FuncType == BufFuncType.BufFuncType_Pack)
		{
			_0024Ex(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p12);
		}
		else if (p1.FuncType == BufFuncType.BufFuncType_Aura)
		{
			_0024fx(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p12);
		}
		else if (p1.FuncType == BufFuncType.BufFuncType_Zoc)
		{
			_0024Fx(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p12);
		}
		else if (p1.FuncType == BufFuncType.BufFuncType_GodDemonBatch)
		{
			_0024gx(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12);
		}
		else
		{
			_0024YW(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12);
		}
	}

	private void _0024WW(ConfigDataActorBufInfo p1, int p2, int p3, BattleActorChar p4, ActorSkillBase p5, ActorPassiveSkill p6, ActorBufBase p7, bool p8)
	{
		BattleActorChar battleActorChar = null;
		if (p4 != null)
		{
			battleActorChar = p4;
		}
		else if (p5 != null)
		{
			battleActorChar = p5._0024WtC() as BattleActorChar;
		}
		else if (p6 != null)
		{
			battleActorChar = p6._0024WtC() as BattleActorChar;
		}
		else if (p7 != null)
		{
			battleActorChar = p7._0024al();
		}
		if (battleActorChar == null)
		{
			return;
		}
		foreach (ActorBufBase item in battleActorChar._0024NhC(BufFuncType.BufFuncType_ProvideExtraBufWhenAttachBuf))
		{
			int num = 0;
			ActorBufProvideExtraBufWhenAttachBuf actorBufProvideExtraBufWhenAttachBuf = item as ActorBufProvideExtraBufWhenAttachBuf;
			if (actorBufProvideExtraBufWhenAttachBuf != null && actorBufProvideExtraBufWhenAttachBuf._0024WlC())
			{
				int num2 = actorBufProvideExtraBufWhenAttachBuf._0024tQ();
				if (num2 != -1)
				{
					ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num2);
					if (p1.IsSubsetOfCategory(configDataBufCategorySetInfo.Categories) && _0024ZhC(num2) > 0)
					{
						num = actorBufProvideExtraBufWhenAttachBuf._0024SQ();
					}
				}
				else
				{
					num = actorBufProvideExtraBufWhenAttachBuf._0024SQ();
				}
			}
			if (num != 0)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
				_0024YW(configDataActorBufInfo, p2, p3, BufSrcType.BuffApply, null, null, null, actorBufProvideExtraBufWhenAttachBuf, p9: false, null, p11: false, p8);
				actorBufProvideExtraBufWhenAttachBuf._0024QlC();
			}
		}
	}

	public int _0024xW(ConfigDataActorBufInfo p1, BattleActorChar p2)
	{
		int num = 0;
		if (p2 == null)
		{
			return num;
		}
		foreach (ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe item in p2._0024ohC<ActorBufAddBuffLifeTimeWhenAttachingBuffToTargetByMe>(BufFuncType.BufFuncType_AddBuffLifeTimeWhenAttachingBuffToTargetByMe))
		{
			if (item._0024WlC() && p1.Categories.ContainsForBufCategory((BufCategory)item._0024jJ()))
			{
				num += item._0024JJ();
			}
		}
		return num;
	}

	private static bool _0024XW(ActorBufBase p1, List<BufFuncType> p2)
	{
		if (p1 != null && p2.ContainsForBufFuncType(p1._0024VK()))
		{
			return true;
		}
		return false;
	}

	private bool _0024yW(ActorBufBase p1)
	{
		if (p1 != null && p1._0024al() != m_owner)
		{
			return false;
		}
		return _0024XW(p1, _0024Ll);
	}

	private ActorBufBase _0024YW(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = false, bool p12 = true)
	{
		int iD = p1.ID;
		bool flag = true;
		int num = p2;
		ReplaceRule replaceRule = p1.ReplaceRule;
		ActorBufBase actorBufBase = null;
		PropertiesCache p13 = null;
		if (_0024SHC(p5))
		{
			return null;
		}
		if (!_0024yW(p8))
		{
			foreach (BufCategory category in p1.Categories)
			{
				if (_0024ax(category))
				{
					if (p4 != BufSrcType.AuraApply && p4 != BufSrcType.AreaApply && p4 != BufSrcType.FacilityApply)
					{
						m_env._0024oAb(m_owner as BattleActorBase, ProcessImmuneType.Buf);
					}
					return null;
				}
			}
		}
		if (p1.FuncType == BufFuncType.BufFuncType_CreateAreaBySelfLocation)
		{
			if (_0024ul)
			{
				return null;
			}
			_0024qx();
		}
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Priority:
		{
			int num3 = ((p3 > 0) ? p3 : p1.LifeTime);
			num3 += _0024xW(p1, p5);
			foreach (ActorBufBase buf in m_bufList)
			{
				if (buf.Config.SubType == p1.SubType)
				{
					if (p1.Priority > buf.Config.Priority)
					{
						actorBufBase = buf;
						break;
					}
					if (p1.Priority == buf.Config.Priority && _0024VW(num3, buf._0024Fl()))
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
			actorBufBase = _0024ihC(iD);
			break;
		case ReplaceRule.ReplaceRule_Ignore:
			if (_0024ihC(iD) != null)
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
			if (num4 >= p1.OverlapMax)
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
				if (buf3._0024bl() == p5)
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
			if (num5 >= p1.OverlapMax)
			{
				actorBufBase = actorBufBase6;
			}
			break;
		}
		case ReplaceRule.ReplaceRule_Accumulate:
		{
			ActorBufBase actorBufBase3 = _0024ihC(iD);
			if (actorBufBase3 != null && actorBufBase3._0024xK() <= actorBufBase3.Config.LevelMax)
			{
				actorBufBase = actorBufBase3;
				num += actorBufBase3._0024xK();
				if (num > actorBufBase3.Config.LevelMax)
				{
					num = actorBufBase3.Config.LevelMax;
				}
				p4 = actorBufBase3.SrcType;
				if (actorBufBase3._0024wlC())
				{
					p13 = new PropertiesCache(actorBufBase3._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_AccumulateBySource:
		{
			ActorBufBase actorBufBase4 = _0024IhC(iD, p5);
			if (actorBufBase4 != null && actorBufBase4._0024xK() <= actorBufBase4.Config.LevelMax)
			{
				actorBufBase = actorBufBase4;
				num += actorBufBase4._0024xK();
				if (num > actorBufBase4.Config.LevelMax)
				{
					num = actorBufBase4.Config.LevelMax;
				}
				if (actorBufBase4._0024wlC())
				{
					p13 = new PropertiesCache(actorBufBase4._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_TimeRemain:
		{
			int num2 = ((p3 > 0) ? p3 : p1.LifeTime);
			num2 += _0024xW(p1, p5);
			foreach (ActorBufBase buf4 in m_bufList)
			{
				if (buf4.Config.SubType == p1.SubType)
				{
					if (_0024VW(num2, buf4._0024Fl()))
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
			if (!p11)
			{
				_0024Ox(iD, num);
			}
			num = _0024ox(iD);
			if (num > p1.LevelMax)
			{
				num = p1.LevelMax;
			}
			ActorBufBase actorBufBase2 = _0024ihC(iD);
			if (actorBufBase2 != null && actorBufBase2._0024xK() <= actorBufBase2.Config.LevelMax)
			{
				actorBufBase = actorBufBase2;
				p4 = actorBufBase2.SrcType;
				if (actorBufBase2._0024wlC())
				{
					p13 = new PropertiesCache(actorBufBase2._0024yl());
				}
			}
			break;
		}
		case ReplaceRule.ReplaceRule_AccumulateTimeMax:
		{
			int val = ((p3 > 0) ? p3 : p1.LifeTime);
			foreach (ActorBufBase buf5 in m_bufList)
			{
				if (buf5.Config.SubType == p1.SubType)
				{
					actorBufBase = buf5;
					num += buf5._0024xK();
					p3 = Math.Max(val, buf5._0024Fl());
					break;
				}
			}
			break;
		}
		}
		if (actorBufBase != null)
		{
			_0024hx(actorBufBase, p2: true);
		}
		_0024Sl = true;
		if (flag)
		{
			ActorBufBase actorBufBase7 = _0024Ax(iD, num, p3, p4, p5, p6, p7, p8, p13);
			if (actorBufBase7 != null)
			{
				if (p10 == null && m_env._0024kEd() == m_owner && _0024AvA != m_env._0024Wed().FightCmdSequence && p4 != BufSrcType.EventApplyNoExtraLifeTime)
				{
					actorBufBase7._0024jl();
				}
				else if (p10 != null && p10.m_hasExtraLifeTime)
				{
					actorBufBase7._0024jl();
				}
				actorBufBase7._0024zl(p9);
				bool p14 = false;
				if (p8 != null)
				{
					p14 = p8.Config.IsBatchAttachBuf == 1;
				}
				m_env._0024OAb(m_owner as BattleActorBase, actorBufBase7, 0, 0, p14, p12);
				actorBufBase7._0024glC(m_owner as BattleActorChar);
				actorBufBase7._0024aLC(m_owner as BattleActorChar);
				if (_0024Pl != null)
				{
					_0024Pl(0);
				}
				BattleActorChar battleActorChar = m_owner as BattleActorChar;
				_0024zW(battleActorChar, actorBufBase7);
				_0024ZW(battleActorChar, actorBufBase7);
				LogicEventBufAttach p15 = new LogicEventBufAttach(actorBufBase7);
				_0024ml._0024NGC(p15);
				BattleEventBufAttach p16 = new BattleEventBufAttach(actorBufBase7._0024al()._0024wgC(), actorBufBase7._0024wK(), actorBufBase7._0024xK(), p2);
				m_env._0024tgd(p16);
				if (battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer && iD == 741086019)
				{
					string text = battleTeamPlayer._0024uIA();
					DebugUtility._0024VDb("AttachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}, attach level:{4}, level:{5}", battleActorChar._0024wgC(), iD, battleActorChar._0024oGC(), text, p2, actorBufBase7._0024xK());
				}
				return actorBufBase7;
			}
		}
		return null;
	}

	public void _0024zW(BattleActorChar p1, ActorBufBase p2)
	{
		if (p2._0024mLC() && p1 != null)
		{
			if (p1._0024MgC())
			{
				m_env._0024vAb(p1, p1._0024UGC(), p1.GetCurrHp());
			}
			p1._0024XJC();
		}
	}

	private void _0024ZW(BattleActorChar p1, ActorBufBase p2)
	{
		if (m_compMap._0024EfC() != BattleFogVisualFieldRuleType.FixByCareerType)
		{
			if (p2._0024aL())
			{
				p1._0024VI(null, null);
			}
			if ((p2.Config.CanChangeFogVisualField || p2.Config.FuncType == BufFuncType.BufFuncType_ExtraFogVisualFieldRange) && m_compMap._0024EfC() == BattleFogVisualFieldRuleType.ModifyByBuf)
			{
				p1._0024VI(null, null);
			}
		}
	}

	private bool _0024ax(BufCategory p1)
	{
		foreach (ActorBufImmune item in _0024tW<ActorBufImmune>(BufFuncType.BufFuncType_Immune))
		{
			if (!item._0024WlC())
			{
				continue;
			}
			for (int i = 0; i < item.Config.FuncParams.Count; i++)
			{
				if (ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(item.Config.FuncParams.get_Item(i)).Categories.ContainsForBufCategory(p1))
				{
					return true;
				}
			}
		}
		return false;
	}

	private ActorBufBase _0024Ax(int p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, PropertiesCache p9)
	{
		ActorBufBase actorBufBase = ActorBufFactory._0024YO(_0024drC(), p1, p2, p3, p4, p5, p6, p7, p8);
		if (actorBufBase != null)
		{
			if (!actorBufBase._0024mLC())
			{
				if (p6 != null)
				{
					if (p6._0024WtC() != m_owner)
					{
						actorBufBase._0024wl(p6._0024yCA());
						if (p6._0024WtC() != null)
						{
							PropertiesCache p10 = new PropertiesCache(((IBattleActorCompOwner)p6._0024WtC())._0024qtC());
							actorBufBase._0024Xl(p10, p9);
						}
					}
				}
				else
				{
					bool flag = false;
					if (p8 != null)
					{
						PropertiesCache propertiesCache = p8._0024xl();
						if (propertiesCache != null)
						{
							actorBufBase._0024wl(propertiesCache);
							flag = true;
							if (p8._0024al() != null)
							{
								PropertiesCache p11 = new PropertiesCache(((IBattleActorCompOwner)p8._0024al())._0024qtC());
								actorBufBase._0024Xl(p11, p9);
							}
						}
					}
					if (!flag && p5 != null && p5 != m_owner)
					{
						PropertiesCache p12 = new PropertiesCache(((IBattleActorCompOwner)p5)._0024qtC());
						actorBufBase._0024wl(p12);
						actorBufBase._0024Xl(p12, p9);
					}
				}
			}
			_0024bx(actorBufBase);
		}
		else
		{
			DebugUtility._0024WDb("ActorBufFactory.CreateActorBuf fail bufId:{0}", p1);
		}
		return actorBufBase;
	}

	private void _0024bx(ActorBufBase p1)
	{
		m_bufList.Add(p1);
		_0024Nl = true;
		if (_0024cx(p1._0024VK()))
		{
			_0024ol.Add(p1);
		}
		if (p1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			m_bufAuras.Add(p1);
		}
		else if (p1.SrcType == BufSrcType.AuraApply)
		{
			m_bufAuraApplys.Add(p1);
		}
		if (p1.SrcType == BufSrcType.AreaApply)
		{
			m_bufAreaApplys.Add(p1);
		}
		if (p1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			m_bufZocs.Add(p1);
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_SignChange)
		{
			m_bufSignChanges.Clear();
			m_bufSignChanges.Add(p1);
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_MirrorSkill)
		{
			_0024Ol++;
		}
	}

	private void _0024Bx(ActorBufBase p1)
	{
		m_bufList.Remove(p1);
		_0024Nl = true;
		if (_0024cx(p1._0024VK()))
		{
			_0024ol.Remove(p1);
		}
		_0024Sl = true;
		if (p1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			m_bufAuras.Remove(p1);
		}
		else if (p1.SrcType == BufSrcType.AuraApply)
		{
			m_bufAuraApplys.Remove(p1);
		}
		if (p1.SrcType == BufSrcType.AreaApply)
		{
			m_bufAreaApplys.Remove(p1);
		}
		if (p1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			m_bufZocs.Remove(p1);
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_SignChange)
		{
			m_bufSignChanges.Remove(p1);
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_MirrorSkill)
		{
			_0024Ol--;
		}
	}

	private static bool _0024cx(BufFuncType p1)
	{
		if (p1 != BufFuncType.BufFuncType_NoSensation)
		{
			return p1 == BufFuncType.BufFuncType_NoSensationCategorySet;
		}
		return true;
	}

	private void _0024Cx(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true)
	{
		foreach (int funcParam in p1.FuncParams)
		{
			if (funcParam == p1.ID)
			{
				DebugUtility._0024WDb("AttachBufBatch budId:{0} child buf:{1} is same", p1.ID, funcParam);
			}
			else if (ConfigDataLoader.Instance.GetConfigDataActorBufInfo(funcParam) != null)
			{
				_0024AHC(funcParam, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11);
			}
			else
			{
				DebugUtility._0024WDb("AttachBufBatch budId:{0} child buf:{1} is null", p1.ID, funcParam);
			}
		}
	}

	private void _0024dx(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9)
	{
		ConfigDataBufRandomGroupInfo configDataBufRandomGroupInfo = ConfigDataLoader.Instance.GetConfigDataBufRandomGroupInfo(p1.FuncParams.get_Item(0));
		if (configDataBufRandomGroupInfo == null)
		{
			DebugUtility._0024WDb("randomGroupInfo is null budId:{0} confBuf.FuncParams[0]:{1}", p1.ID, p1.FuncParams.get_Item(0));
			return;
		}
		foreach (int item in _0024Dx(p1, configDataBufRandomGroupInfo.BufRandomItemList))
		{
			_0024AHC(item, p2, p3, p4, p5, p6, p7, p8, p9: false, null, p9);
		}
	}

	private List<int> _0024Dx(ConfigDataActorBufInfo p1, List<BufRandomItem> p2)
	{
		int num = p1.FuncParams.get_Item(1);
		num = ((num > 0) ? num : int.MaxValue);
		List<int> list = new List<int>();
		if (p1.FuncParams.Count > 2 && p1.FuncParams.get_Item(2) == 1)
		{
			List<BufRandomItem> list2 = new List<BufRandomItem>();
			List<BufRandomItem> list3 = new List<BufRandomItem>();
			foreach (BufRandomItem item in p2)
			{
				if (_0024ihC(item.Id) == null)
				{
					list2.Add(item);
				}
				else
				{
					list3.Add(item);
				}
			}
			_0024ex(list2, num, list);
			_0024ex(list3, num - list.Count, list);
		}
		else
		{
			_0024ex(p2, num, list);
		}
		return list;
	}

	private void _0024ex(List<BufRandomItem> p1, int p2, List<int> p3)
	{
		if (p2 <= 0)
		{
			return;
		}
		if (p2 >= p1.Count)
		{
			foreach (BufRandomItem item in p1)
			{
				p3.Add(item.Id);
			}
			return;
		}
		List<int> list = new List<int>(p2);
		SelectByWeight._0024Uf((int num2) => (p1.Count > num2) ? p1.get_Item(num2).Value : (-1), p2, (int p4) => m_owner._0024OtC()._0024Rgd(p4), list);
		for (int num = 0; num < list.Count; num++)
		{
			p3.Add(p1.get_Item(list.get_Item(num)).Id);
		}
	}

	private void _0024Ex(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true)
	{
		ActorBufPack actorBufPack = _0024ihC(p1.ID) as ActorBufPack;
		ActorBufPack actorBufPack2 = _0024YW(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11: false, p11) as ActorBufPack;
		if (actorBufPack != null && actorBufPack2 != null && actorBufPack != actorBufPack2 && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_OverlapBySrc && actorBufPack.Config.ReplaceRule != ReplaceRule.ReplaceRule_Overlap)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (m_bufList.Contains(item) && !_0024Hx(item, p2: true))
				{
					_0024Nx(item, p2: true);
					_0024ix(item, p2: true);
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
				ActorBufBase actorBufBase = _0024YW(configDataActorBufInfo, Math.Min(actorBufPack2._0024xK(), configDataActorBufInfo.LevelMax), p3, p4, p5, p6, p7, p8, p9, p10, p11: false, p11);
				if (actorBufBase != null)
				{
					actorBufPack2._0024oP(actorBufBase);
				}
			}
			else
			{
				DebugUtility._0024WDb("childBufId not exists bufId" + item2);
			}
		}
	}

	private void _0024fx(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true)
	{
		if (!(_0024YW(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11: false, p11) is ActorBufAura actorBufAura))
		{
			return;
		}
		List<BattleActorBase> list = actorBufAura._0024IK();
		foreach (BattleActorBase item in list)
		{
			item._0024AHC(actorBufAura._0024lK(), p2, p3, BufSrcType.AuraApply, (BattleActorChar)m_owner, p6, p7, actorBufAura, p9: false, null, p11);
		}
		actorBufAura._0024nK(list);
	}

	private void _0024Fx(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = true)
	{
		if (_0024YW(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11: false, p11) is ActorBufZoc actorBufZoc)
		{
			actorBufZoc._0024bv();
		}
	}

	private void _0024gx(ConfigDataActorBufInfo p1, int p2, int p3, BufSrcType p4, BattleActorChar p5, ActorSkillBase p6, ActorPassiveSkill p7, ActorBufBase p8, bool p9 = false, BuffExtraLifeTimeSetByThisInfoWhenAttach p10 = null, bool p11 = false, bool p12 = true)
	{
		int num = -1;
		ActorSign p13 = ActorSign.ActorSign_None;
		BattleActorChar battleActorChar = ((p5 != null) ? p5 : ((BattleActorChar)m_owner));
		bool flag = true;
		if (battleActorChar._0024QjC())
		{
			if (!battleActorChar._0024tjC(p1: true, out p13))
			{
				flag = false;
			}
		}
		else
		{
			p13 = battleActorChar._0024XgC();
		}
		if (flag)
		{
			for (int i = 0; i < p1.FuncParams.Count; i += 2)
			{
				if (p1.FuncParams.get_Item(i) == (int)p13)
				{
					num = p1.FuncParams.get_Item(i + 1);
					break;
				}
			}
		}
		if (num < 0)
		{
			if (p1.FuncParams.Count % 2 == 1 && p1.FuncParams.get_Item(p1.FuncParams.Count - 1) == 1)
			{
				return;
			}
			int p14 = p1.FuncParams.Count / 2;
			int num2 = m_env._0024Rgd(p14);
			num = p1.FuncParams.get_Item(2 * num2 + 1);
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num);
		if (configDataActorBufInfo != null)
		{
			_0024wW(configDataActorBufInfo, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12);
			return;
		}
		DebugUtility._0024WDb("AttachBufGodDemonBatch BufId conf error bufId：{0}", num);
	}

	protected List<ActorBufBase> _0024Gx(BufDetachPeriod p1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.DetachPeriod == p1)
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

	private void _0024OQC(ActorBufBase p1)
	{
		_0024hx(p1);
	}

	void IBattleActorBufContainer._0024bHC(ActorBufBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OQC
		this._0024OQC(p1);
	}

	private void _0024pQC(int p1)
	{
		_0024Ix(p1);
	}

	void IBattleActorBufContainer._0024BHC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pQC
		this._0024pQC(p1);
	}

	public void _0024cHC(ActorBufBase p1, int p2)
	{
		if (p1._0024VK() == BufFuncType.BufFuncType_Pack && p1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024cHC(item, p2);
			}
		}
		if (!m_bufList.Contains(p1) || p2 < 1)
		{
			return;
		}
		int num = p1._0024xK();
		if (p2 >= num)
		{
			if (p1.Config.CanBeDispersed || p1.Config.FuncType == BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel)
			{
				_0024hx(p1);
				return;
			}
			p2 = num - 1;
		}
		p1._0024il(p2);
		m_env._0024PAb(m_owner as BattleActorBase, p1);
	}

	protected void _0024hx(ActorBufBase p1, bool p2 = false)
	{
		if ((m_bufList.Contains(p1) && _0024Hx(p1, p2)) || !m_bufList.Contains(p1) || m_detachBufList.Contains(p1))
		{
			return;
		}
		m_detachBufList.Add(p1);
		_0024Nx(p1, p2);
		m_detachBufList.Remove(p1);
		if (p1._0024zK() != null)
		{
			_0024hx(p1._0024zK());
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			if (!(p1 is ActorBufPack actorBufPack))
			{
				return;
			}
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (m_bufList.Contains(item))
				{
					_0024Nx(item, p2);
					if (item._0024VK() == BufFuncType.BufFuncType_Aura && item is ActorBufAura p3)
					{
						_0024sx(p3);
					}
					_0024ix(item, p2);
				}
			}
			_0024ix(p1, p2);
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_Aura)
		{
			if (p1 is ActorBufAura p4)
			{
				_0024sx(p4);
				_0024ix(p1, p2);
			}
		}
		else if (p1._0024VK() == BufFuncType.BufFuncType_Zoc)
		{
			if (p1 is ActorBufZoc p5)
			{
				_0024tx(p5);
				_0024ix(p1, p2);
			}
		}
		else
		{
			_0024ix(p1, p2);
		}
	}

	private bool _0024Hx(ActorBufBase p1, bool p2)
	{
		ActorBufBase actorBufBase = p1;
		while (actorBufBase._0024zK() != null)
		{
			actorBufBase = actorBufBase._0024zK();
		}
		foreach (ActorBufReviveAfterDead item in _0024ohC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
		{
			if (!item.IsRevivePending)
			{
				continue;
			}
			for (ActorBufBase actorBufBase2 = item; actorBufBase2 != null; actorBufBase2 = actorBufBase2._0024zK())
			{
				if (actorBufBase2 == actorBufBase)
				{
					if (_0024pl == null)
					{
						_0024pl = new List<KeyValuePair<ActorBufBase, bool>>();
					}
					if (!_0024pl.Any((KeyValuePair<ActorBufBase, bool> keyValuePair) => keyValuePair.Key == p1))
					{
						_0024pl.Add(new KeyValuePair<ActorBufBase, bool>(p1, p2));
					}
					return true;
				}
			}
		}
		return false;
	}

	public void _0024PQC()
	{
		foreach (ActorBufReviveAfterDead item in _0024ohC<ActorBufReviveAfterDead>(BufFuncType.BufFuncType_ReviveAfterDead))
		{
			item.IsRevivePending = false;
		}
		List<KeyValuePair<ActorBufBase, bool>> list = _0024pl;
		_0024pl = null;
		if (list == null)
		{
			return;
		}
		foreach (KeyValuePair<ActorBufBase, bool> item2 in list)
		{
			_0024hx(item2.Key, item2.Value);
		}
	}

	private void _0024ix(ActorBufBase p1, bool p2 = false)
	{
		_0024Bx(p1);
		p1._0024jlC();
		m_env._0024pAb(m_owner as BattleActorBase, p1);
		if (_0024Pl != null)
		{
			_0024Pl(0);
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		_0024zW(battleActorChar, p1);
		_0024ZW(battleActorChar, p1);
		LogicEventBufDetach p3 = new LogicEventBufDetach(p1, p2);
		_0024ml._0024NGC(p3);
		BattleEventBufDetach p4 = new BattleEventBufDetach(battleActorChar._0024wgC(), p1._0024wK());
		m_env._0024tgd(p4);
		if (battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer && p1._0024wK() == 741086019)
		{
			string text = battleTeamPlayer._0024uIA();
			DebugUtility._0024VDb("DetachBufInternal actorId:{0}, bufId:{1}, pos:{2}, playerCtx:{3}", battleActorChar._0024wgC(), p1._0024wK(), battleActorChar._0024oGC(), text);
		}
	}

	protected void _0024Ix(int p1)
	{
		ActorBufBase actorBufBase = _0024ihC(p1);
		if (actorBufBase != null)
		{
			_0024hx(actorBufBase);
		}
	}

	private int _0024qQC(BufCategory p1, int p2, bool p3)
	{
		return _0024dHC(new BufCategory[1] { p1 }, p2, p3);
	}

	int IBattleActorBufContainer._0024CHC(BufCategory p1, int p2, bool p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qQC
		return this._0024qQC(p1, p2, p3);
	}

	public int _0024dHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null, bool p5 = false)
	{
		return _0024jx(p1, p2, p3, p4, p5: false, null, p5);
	}

	public int _0024DHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4, bool p5, Func<ActorBufBase, bool> p6, bool p7 = false)
	{
		return _0024jx(p1, p2, p3, p4, p5, p6, p7);
	}

	protected int _0024jx(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null, bool p5 = false, Func<ActorBufBase, bool> p6 = null, bool p7 = false)
	{
		if (p2 == 0)
		{
			return 0;
		}
		int num = ((p2 > 0) ? p2 : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((buf.Config.CanBeDispersed | p5) && buf._0024Dl(p1) && (p4 == null || buf._0024bl() == p4) && (p6 == null || p6(buf)) && (!p7 || buf._0024ALC()))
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
		ShuffleTools._0024Wf(m_env, list, out var p8);
		ActorBufPreventDisperseBufProcessWithBufLevel actorBufPreventDisperseBufProcessWithBufLevel = null;
		List<BufCategory> p9 = new List<BufCategory>();
		int num3 = 0;
		List<ActorBufPreventDisperseBufProcessWithBufLevel> list2 = null;
		if (p3)
		{
			foreach (ActorBufPreventDisperseBufProcessWithBufLevel item in _0024tW<ActorBufPreventDisperseBufProcessWithBufLevel>(BufFuncType.BufFuncType_PreventDisperseBufProcessWithBufLevel))
			{
				if (!item._0024zq(p1))
				{
					continue;
				}
				if (item._0024Yq())
				{
					if (list2 == null)
					{
						list2 = new List<ActorBufPreventDisperseBufProcessWithBufLevel>();
					}
					list2.Add(item);
				}
				else if (actorBufPreventDisperseBufProcessWithBufLevel == null)
				{
					actorBufPreventDisperseBufProcessWithBufLevel = item;
					num3 = actorBufPreventDisperseBufProcessWithBufLevel._0024xK();
					p9 = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(actorBufPreventDisperseBufProcessWithBufLevel._0024yq()).Categories;
				}
			}
		}
		if (p3 && (actorBufPreventDisperseBufProcessWithBufLevel != null || list2 != null))
		{
			if (num == int.MaxValue)
			{
				num = p8.Count;
			}
			List<ActorBufBase> list3 = new List<ActorBufBase>();
			for (; i < num; i++)
			{
				foreach (ActorBufBase item2 in p8)
				{
					if (list3.Contains(item2) || _0024ihC(item2._0024wK()) == null)
					{
						continue;
					}
					bool flag = false;
					if (item2.Config.CanBePreventDisperse && list2 != null)
					{
						foreach (ActorBufPreventDisperseBufProcessWithBufLevel item3 in list2)
						{
							if (item3._0024zq(p1))
							{
								RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(item3._0024yq()).Categories;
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
						list3.Add(item2);
					}
					else if (num3 > 0 && actorBufPreventDisperseBufProcessWithBufLevel._0024WlC() && item2.Config.CanBePreventDisperse && item2._0024dl(p9))
					{
						num3--;
						_0024cHC(actorBufPreventDisperseBufProcessWithBufLevel, 1);
					}
					else
					{
						list3.Add(item2);
						num2++;
						_0024hx(item2);
					}
					break;
				}
			}
		}
		else
		{
			foreach (ActorBufBase item4 in p8)
			{
				if (i >= num)
				{
					break;
				}
				if (_0024ihC(item4._0024wK()) != null)
				{
					i++;
					num2++;
					_0024hx(item4);
				}
			}
		}
		return num2;
	}

	public int _0024mHC(int p1, int p2, bool p3)
	{
		ConfigDataBufCategorySetInfo configDataBufCategorySetInfo = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p1);
		if (configDataBufCategorySetInfo == null)
		{
			DebugUtility._0024WDb("ActorBufSpreadBufBySelf::OnTriggerAction bufCategorySetInfo == null BufCategorySetId:{0}", p1);
			return 0;
		}
		return _0024dHC(configDataBufCategorySetInfo.Categories, p2, p3);
	}

	public int _0024MHC(IEnumerable<BufCategory> p1, int p2, bool p3, BattleActorChar p4 = null)
	{
		return _0024jx(p1, p2, p3, p4, p5: true);
	}

	public int _0024eHC(IEnumerable<BufCategory> p1, int p2, int p3, int p4, int p5, int p6, int p7)
	{
		if (p2 == 0)
		{
			return 0;
		}
		int num = ((p2 > 0) ? p2 : int.MaxValue);
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((p5 == 1 && (!buf._0024Zl() || buf.TurnAfterSteal != 0)) || (p6 == 1 && buf._0024Il()))
			{
				continue;
			}
			if (p7 == 0)
			{
				if (buf._0024Dl(p1) && buf.Config.LifeTime > 0)
				{
					if (list == null)
					{
						list = new List<ActorBufBase>();
					}
					list.Add(buf);
				}
			}
			else if (buf._0024wK() == p7 && buf.Config.LifeTime > 0)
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
		ShuffleTools._0024Wf(m_env, list, out var p8);
		foreach (ActorBufBase item in p8)
		{
			if (num2 >= num)
			{
				break;
			}
			if (!item._0024kl() && !item._0024Ol())
			{
				num2++;
				switch (p4)
				{
				case 0:
					item._0024ylC(p3);
					break;
				case 1:
					item._0024ylC(-p3);
					break;
				}
				_0024KHC(item, p2: false);
			}
		}
		return num2;
	}

	public int _0024EHC(IEnumerable<BufCategory> p1, int p2, int p3)
	{
		if (p2 == 0)
		{
			return 0;
		}
		List<ActorBufBase> list = new List<ActorBufBase>();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (p3 == 0)
			{
				if (buf._0024Dl(p1))
				{
					list.Add(buf);
				}
			}
			else if (buf._0024wK() == p3)
			{
				list.Add(buf);
			}
		}
		if (list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		ShuffleTools._0024Wf(m_env, list, out var p4);
		int num2 = ((p2 > 0) ? p2 : int.MaxValue);
		foreach (ActorBufBase item in p4)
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

	public void _0024fHC(int p1, int p2, int p3)
	{
		ActorBufBase actorBufBase = _0024ihC(p1);
		if (actorBufBase != null)
		{
			_0024wW(actorBufBase.Config, p2, actorBufBase._0024Fl(), actorBufBase.SrcType, actorBufBase._0024bl(), actorBufBase._0024Bl(), actorBufBase._0024cl(), actorBufBase._0024Cl(), p9: false, null, p11: true);
		}
	}

	private List<BufCategory> _0024QQC()
	{
		List<BufCategory> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.IgnoreTargetCategories.Count == 0 || !buf._0024WlC())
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

	List<BufCategory> IBattleActorBufContainer._0024FHC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QQC
		return this._0024QQC();
	}

	private void _0024rQC(int p1)
	{
		int num = m_compBasicCommon._0024TNC();
		if (num != p1)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(num);
			List<int> p2 = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			List<int> p3 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			_0024GHC(BufSrcType.TalentPassiveSkill, p2, p3);
			int? p4 = null;
			if (configDataPassiveSkillInfo2 != null)
			{
				p4 = p1;
			}
			m_compBasicCommon._0024aoC(p4);
		}
	}

	void IBattleActorBufContainer._0024gHC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rQC
		this._0024rQC(p1);
	}

	public void _0024GHC(BufSrcType p1, List<int> p2, List<int> p3)
	{
		if (!(m_owner is BattleActorChar battleActorChar))
		{
			return;
		}
		List<int> list = p2.ListExcept(p3);
		List<int> list2 = p3.ListExcept(p2);
		foreach (int item in list)
		{
			ActorBufBase actorBufBase = battleActorChar._0024ihC(item);
			if (actorBufBase != null)
			{
				battleActorChar._0024bHC(actorBufBase);
			}
		}
		foreach (int item2 in list2)
		{
			battleActorChar._0024AHC(item2, 1, -1, p1, battleActorChar, null, null, null);
		}
	}

	private void _0024RQC(ActorBufBase p1)
	{
		if (p1 is IActorBufWithCountLimit actorBufWithCountLimit)
		{
			int num = actorBufWithCountLimit._0024ULC();
			if (num > 0)
			{
				for (int num2 = m_bufListAsSrcActor.Count - 1; num2 >= 0; num2--)
				{
					ActorBufBase actorBufBase = m_bufListAsSrcActor.get_Item(num2);
					if (actorBufBase._0024VK() == p1._0024VK())
					{
						if (actorBufBase._0024al() == p1._0024al())
						{
							m_bufListAsSrcActor.set_Item(num2, p1);
							return;
						}
						if (num <= 1)
						{
							actorBufBase._0024al()._0024bHC(actorBufBase);
							break;
						}
						num--;
					}
				}
			}
		}
		m_bufListAsSrcActor.Add(p1);
	}

	void IBattleActorBufContainer._0024hHC(ActorBufBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RQC
		this._0024RQC(p1);
	}

	private void _0024sQC(ActorBufBase p1)
	{
		int num = m_bufListAsSrcActor.FindIndex((ActorBufBase actorBufBase) => actorBufBase._0024WK() == p1._0024WK() && actorBufBase._0024al()._0024wgC() == p1._0024al()._0024wgC());
		if (num >= 0)
		{
			m_bufListAsSrcActor.RemoveAt(num);
		}
	}

	void IBattleActorBufContainer._0024HHC(ActorBufBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sQC
		this._0024sQC(p1);
	}

	public void _0024iHC<T>(ref List<T> p1, Func<BattleGrid, BattleActorChar, bool> p2, bool p3, int p4) where T : IBattleGridWrapper, new()
	{
		foreach (ActorBufBase item in m_bufListAsSrcActor)
		{
			if (item._0024VK() == BufFuncType.BufFuncType_ExtraSkillRange && item is ActorBufExtraSkillRange actorBufExtraSkillRange && actorBufExtraSkillRange._0024WlC())
			{
				BattleActorChar battleActorChar = actorBufExtraSkillRange._0024al();
				if (battleActorChar != null && !battleActorChar._0024kkC())
				{
					actorBufExtraSkillRange._0024WO(ref p1, p2, p3, p4);
				}
			}
		}
	}

	public bool _0024IHC(HealInfo p1)
	{
		if (_0024vW(FightLogicFlag.FightLogicFlag_HealDisable) && !_0024Jx())
		{
			p1.m_heal = 0;
			p1.m_showHeal = 0;
			p1.m_flag |= HealInfo.HealFlag.Immune;
			return true;
		}
		return false;
	}

	private bool _0024Jx()
	{
		foreach (ActorBufBase item in _0024tW<ActorBufBase>(BufFuncType.BufFuncType_Heal2Damage))
		{
			if (item._0024WlC())
			{
				return true;
			}
		}
		foreach (ActorBufBase item2 in _0024tW<ActorBufBase>(BufFuncType.BufFuncType_HealSource2Damage))
		{
			if (item2._0024WlC())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024jHC(IBufProvider p1)
	{
		_0024bOC(p1);
		_0024Kx(p1);
	}

	public void _0024JHC(BufSrcType p1, int p2)
	{
		List<IBufProvider> list = null;
		foreach (IBufProvider item in _0024Ml)
		{
			if (item._0024joC() == p1 && item is IGetIdentity getIdentity && getIdentity._0024Qdd() == p2)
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
			_0024BOC(item2);
		}
		foreach (IBufProvider item3 in list)
		{
			foreach (int item4 in item3._0024JoC())
			{
				ActorBufBase actorBufBase = _0024ihC(item4);
				if (actorBufBase != null && actorBufBase.SrcType == p1)
				{
					_0024hx(actorBufBase);
				}
			}
		}
	}

	public void _0024kHC(IEnumerable<BufCategory> p1, int p2, int p3, bool p4, bool p5)
	{
		if (m_compBasicCtx._0024iGC() || p2 == 0)
		{
			return;
		}
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if ((!p5 || (buf._0024Zl() && buf.TurnAfterSteal == 0)) && buf._0024Dl(p1) && buf.Config.LifeTime > 0)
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
		int num = ((p2 > 0) ? p2 : int.MaxValue);
		List<ActorBufBase> p6;
		if (list.Count > num)
		{
			ShuffleTools._0024wf(m_env, list, out p6);
		}
		else
		{
			p6 = list;
		}
		int num2 = 0;
		foreach (ActorBufBase item in p6)
		{
			if (num2 >= num)
			{
				break;
			}
			num2++;
			if (p4)
			{
				_0024DrC(item, p3);
			}
			else
			{
				_0024cHC(item, p3);
			}
		}
	}

	public bool _0024KHC(ActorBufBase p1, bool p2)
	{
		if (p2 || p1._0024kl() || p1._0024Ol())
		{
			_0024Mx(p1);
			_0024hx(p1);
			return true;
		}
		return false;
	}

	public void _0024lHC()
	{
		if (OwnerChar._0024ntC()._0024kkC() && _0024tl)
		{
			_0024qx();
			m_bufAreaApplys.Clear();
			m_bufList.Clear();
			_0024nl = 0;
			_0024Nl = false;
			_0024ol.Clear();
			m_bufAuras.Clear();
			m_bufAuraApplys.Clear();
			m_bufZocs.Clear();
			m_bufSignChanges.Clear();
			_0024Ol = 0;
			_0024Sl = true;
		}
	}

	public void _0024LHC()
	{
		_0024tl = true;
	}

	private int _0024SQC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, List<BattleActorBase> p4)
	{
		ShuffleTools._0024wf(m_env, p1._0024LhC(), out var p5);
		int num = ((p3 > 0) ? p3 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in p5)
		{
			if (item._0024kl() || !item.Config.CanSteal || !item._0024Dl(p2))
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
			_0024AHC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, p9: true);
			if (p4 != null && p4.Count > 0)
			{
				foreach (BattleActorBase item2 in p4)
				{
					item2._0024AHC(item._0024wK(), item._0024xK(), item._0024Fl(), BufSrcType.SkillAttach, battleActorCompOwner3 as BattleActorChar, null, null, null, p9: true);
				}
			}
			if (item.Config.CanBeDispersed)
			{
				p1._0024bHC(item);
			}
			num2++;
			if (num2 >= num)
			{
				break;
			}
		}
		return num2;
	}

	int IBattleActorBufContainer._0024nHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, List<BattleActorBase> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SQC
		return this._0024SQC(p1, p2, p3, p4);
	}

	private void _0024tQC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3)
	{
		ShuffleTools._0024wf(m_env, p1._0024LhC(), out var p4);
		int num = ((p3 > 0) ? p3 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in p4)
		{
			if (item.Config.CanSteal && item._0024Dl(p2))
			{
				if (item._0024bl() == null)
				{
					_0024AHC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null);
				}
				else
				{
					_0024AHC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl());
				}
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
	}

	void IBattleActorBufContainer._0024NHC(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tQC
		this._0024tQC(p1, p2, p3);
	}

	private int _0024sOE(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4)
	{
		ShuffleTools._0024wf(m_env, p1._0024LhC(), out var p5);
		int num = ((p3 > 0) ? p3 : int.MaxValue);
		int num2 = 0;
		foreach (ActorBufBase item in p5)
		{
			if (item.Config.CanSteal && item._0024Dl(p2))
			{
				if (p4)
				{
					_0024AHC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl(), p9: true);
				}
				else
				{
					_0024AHC(item._0024wK(), item._0024xK(), item.Config.LifeTime, BufSrcType.SkillAttach, m_owner as BattleActorChar, null, null, null, p9: true);
				}
				if (item.Config.CanBeDispersed)
				{
					p1._0024bHC(item);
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

	int IBattleActorBufContainer._0024cIe(BattleActorBase p1, IEnumerable<BufCategory> p2, int p3, bool p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sOE
		return this._0024sOE(p1, p2, p3, p4);
	}

	public void _0024OHC()
	{
		_0024pHC(null);
	}

	public void _0024pHC(IEnumerable<int> p1)
	{
		foreach (ActorBufBase item in m_bufList.ToList())
		{
			bool flag = false;
			if (p1 != null)
			{
				foreach (int item2 in p1)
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
				_0024hx(item);
			}
		}
	}

	public void _0024PHC()
	{
		foreach (ActorBufBase item in m_bufList.ToList())
		{
			if (item.Config.CanBeDispersed)
			{
				_0024hx(item);
			}
		}
	}

	public bool _0024uQC()
	{
		if (_0024Sl)
		{
			_0024kx();
		}
		return _0024rl;
	}

	public bool _0024UQC()
	{
		return _0024vW(FightLogicFlag.FightLogicFlag_QingKungDisable);
	}

	public bool _0024vQC()
	{
		if (_0024Sl)
		{
			_0024kx();
		}
		return _0024Ql;
	}

	public bool _0024QHC()
	{
		if (_0024Sl)
		{
			_0024kx();
		}
		return _0024Rl;
	}

	public bool _0024VQC()
	{
		if (_0024Sl)
		{
			_0024kx();
		}
		return _0024sl;
	}

	private void _0024kx()
	{
		_0024Ql = _0024vW(FightLogicFlag.FightLogicFlag_Jump) && (!_0024vW(FightLogicFlag.FightLogicFlag_JumpDisable) || _0024vW(FightLogicFlag.FightLogicFlag_IgnoreJumpDisable));
		_0024Rl = _0024vW(FightLogicFlag.FightLogicFlag_MoveRapid);
		_0024rl = _0024vW(FightLogicFlag.FightLogicFlag_QingKung) && !_0024vW(FightLogicFlag.FightLogicFlag_QingKungDisable);
		_0024sl = _0024vW(FightLogicFlag.FightLogicFlag_MoveThroughMoreEnemys);
		_0024Sl = false;
	}

	public void _0024bOC(IBufProvider p1)
	{
		if (!_0024Ml.Contains(p1))
		{
			_0024Ml.Add(p1);
		}
	}

	public void _0024BOC(IBufProvider p1)
	{
		if (_0024Ml.Contains(p1))
		{
			_0024Ml.Remove(p1);
		}
	}

	public void _0024wQC()
	{
		foreach (IBufProvider item in _0024Ml)
		{
			_0024Kx(item);
		}
		m_env._0024hAb();
		m_env._0024mfd();
	}

	protected void _0024Kx(IBufProvider p1)
	{
		if (p1._0024joC() == BufSrcType.SkillSelf)
		{
			foreach (ActorSkillBase item in (p1 as IBattleActorCompBufProviderPostiveSkill)._0024prC())
			{
				foreach (int item2 in item._0024JoC())
				{
					_0024AHC(item2, 1, -1, p1._0024joC(), (BattleActorChar)m_owner, item, null, null);
				}
			}
			return;
		}
		if (p1._0024joC() == BufSrcType.PassiveSkill)
		{
			foreach (ActorPassiveSkill item3 in (p1 as IBattleActorCompBufProviderPassiveSkill)._0024OrC())
			{
				foreach (int item4 in item3._0024JoC())
				{
					_0024AHC(item4, 1, -1, p1._0024joC(), (BattleActorChar)m_owner, null, item3, null);
				}
			}
			return;
		}
		if (p1._0024joC() == BufSrcType.TalentPassiveSkill)
		{
			foreach (int item5 in p1._0024JoC())
			{
				IBattleActorCompTalent battleActorCompTalent = p1 as IBattleActorCompTalent;
				_0024AHC(item5, 1, -1, p1._0024joC(), (BattleActorChar)m_owner, null, battleActorCompTalent._0024bJC(), null);
			}
			return;
		}
		foreach (int item6 in p1._0024JoC())
		{
			_0024AHC(item6, 1, -1, p1._0024joC(), (BattleActorChar)m_owner, null, null, null);
		}
	}

	public bool _0024WQC()
	{
		if (_0024vW(FightLogicFlag.FightLogicFlag_MoveDisable))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_MoveDisableSP))
		{
			return true;
		}
		if (_0024XhC(p1: true))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024xQC()
	{
		if (_0024XhC(p1: true))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024XQC()
	{
		if (_0024XhC(p1: false))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024rHC()
	{
		if (_0024XhC(p1: false))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_NearDeath))
		{
			return true;
		}
		return false;
	}

	public bool _0024RHC()
	{
		if (_0024vW(FightLogicFlag.FightLogicFlag_Weak))
		{
			return true;
		}
		return false;
	}

	public bool _0024sHC(BattleActorBase p1)
	{
		if (_0024SHC(p1))
		{
			return true;
		}
		if (_0024vW(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
		{
			return false;
		}
		List<BufCategory> p2 = p1?._0024FHC();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Ul(FightLogicFlag.FightLogicFlag_ImmuneEnemySelect, p2: true, p2))
			{
				RepeatedField<int> fightLogicFlagParams = buf.Config.FightLogicFlagParams;
				if (fightLogicFlagParams == null || fightLogicFlagParams.Count != 1 || p1 == null || !p1._0024WHC((BufCategory)fightLogicFlagParams.get_Item(0)))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024SHC(BattleActorBase p1)
	{
		if (p1 != null && m_compBasicCtx._0024wgC() == p1._0024wgC())
		{
			return false;
		}
		return _0024vW(FightLogicFlag.FightLogicFlag_ImmuneSkillAndBufSelect);
	}

	public bool _0024tHC(BattleActorBase p1, bool p2 = false)
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (p2)
		{
			DebugUtility._0024WDb("CanSelectEnemy targetId={0} owner={1} start", p1._0024wgC(), battleActorBase._0024wgC());
		}
		if (p1._0024sHC(battleActorBase))
		{
			if (p2)
			{
				DebugUtility._0024WDb("CanSelectEnemy targetId={0} IsImmuneEnemySelect", p1._0024wgC());
			}
			return false;
		}
		foreach (ActorBufImmuneSelectSrcActor item in _0024tW<ActorBufImmuneSelectSrcActor>(BufFuncType.BufFuncType_ImmuneSelectSrcActor))
		{
			if (!item._0024WlC())
			{
				continue;
			}
			if (p2)
			{
				DebugUtility._0024WDb("CanSelectEnemy targetId={0} ImmuneSelectSrcActor bufId={0}", p1._0024wgC(), item._0024wK());
			}
			if (item._0024bl() == p1 && !p1._0024xhC(FightLogicFlag.FightLogicFlag_BanImmuneSelect))
			{
				if (p2)
				{
					DebugUtility._0024WDb("CanSelectEnemy targetId={0} HasBufWithFightLogicFlag BanImmuneSelect", p1._0024wgC());
				}
				return false;
			}
		}
		if (!_0024lx(battleActorBase, p1, p2))
		{
			return false;
		}
		return true;
	}

	private bool _0024lx(BattleActorBase p1, BattleActorBase p2, bool p3)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		List<ActorBufBase> list2 = _0024uW(FightLogicFlag.FightLogicFlag_OnlySelectSrcActor);
		if (list2.Count > 0)
		{
			foreach (ActorBufBase item2 in list2)
			{
				if (item2._0024WlC())
				{
					if (item2._0024bl() == p2)
					{
						return true;
					}
					BattleActorChar item = item2._0024bl();
					if (!list.Contains(item))
					{
						list.Add(item);
					}
					if (p3)
					{
						DebugUtility._0024WDb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectSrcActor bufId={0}", p2._0024wgC(), item2._0024wK());
					}
				}
			}
		}
		List<BattleActorChar> list3 = m_env._0024QVC();
		List<ActorBufBase> list4 = _0024uW(FightLogicFlag.FightLogicFlag_OnlySelectWithParam);
		if (list4.Count > 0)
		{
			foreach (ActorBufBase item3 in list4)
			{
				if (!item3._0024WlC() || item3.Config.FightLogicFlagParams.Count == 0)
				{
					continue;
				}
				int p4 = item3.Config.FightLogicFlagParams.get_Item(0);
				foreach (BattleActorChar item4 in list3)
				{
					if (ActorBufTargetFilter._0024vx(p1, item4, p4, item3))
					{
						if (item4 == p2)
						{
							return true;
						}
						if (!list.Contains(item4))
						{
							list.Add(item4);
						}
					}
				}
				if (p3)
				{
					DebugUtility._0024WDb("CheckSelectForOnlySelectTarget targetId={0} OnlySelectWithParam bufId={0}", p2._0024wgC(), item3._0024wK());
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
				else if (item5._0024iGC() || item5._0024kkC())
				{
					list5.Add(item: false);
				}
				else if (BattleTeamTypeRelationship._0024bYA(item5, p1))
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
			if (p3)
			{
				DebugUtility._0024WDb("CheckSelectForOnlySelectTarget targetId={0} false", p2._0024wgC());
			}
			return false;
		}
		return true;
	}

	private bool _0024Lx(BattleActorGroundBuf p1)
	{
		return p1._0024zhC(138, 1, p3: false);
	}

	public bool _0024THC(BattleActorBase p1)
	{
		if (_0024vW(FightLogicFlag.FightLogicFlag_IngoreFogGrid))
		{
			return true;
		}
		BattleActorGroundBuf battleActorGroundBuf = p1._0024pGC()._0024OH();
		bool flag = true;
		if (battleActorGroundBuf == null)
		{
			flag = false;
		}
		else if (!_0024Lx(battleActorGroundBuf))
		{
			flag = false;
		}
		if (!flag)
		{
			return true;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		BattleActorGroundBuf battleActorGroundBuf2 = battleActorBase._0024pGC()._0024OH();
		bool flag2 = true;
		if (battleActorGroundBuf2 == null)
		{
			flag2 = false;
		}
		else if (!_0024Lx(battleActorGroundBuf2))
		{
			flag2 = false;
		}
		if (!BattleTeamTypeRelationship._0024bYA(p1, battleActorBase))
		{
			if (BattleTeamTypeRelationship._0024bYA(battleActorGroundBuf, p1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024bYA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		if (BattleTeamTypeRelationship._0024bYA(p1, battleActorBase))
		{
			if (!BattleTeamTypeRelationship._0024bYA(battleActorGroundBuf, p1))
			{
				if (!flag2)
				{
					return false;
				}
				if (BattleTeamTypeRelationship._0024bYA(battleActorGroundBuf2, battleActorBase))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public void _0024yHC()
	{
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return;
		}
		foreach (ActorBufAttachBuf4SelfByPosChange item in _0024tW<ActorBufAttachBuf4SelfByPosChange>(BufFuncType.BufFuncType_AttachBuf4SelfByPosChange))
		{
			if (item != null && battleActorBase._0024oGC() != item._0024bk())
			{
				item._0024QlC();
			}
		}
	}

	public bool _0024WHC(BufCategory p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(p1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024xHC(BufCategory p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(p1) && buf.Config.CanBeDispersed)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024XHC(BufCategory p1)
	{
		int num = 0;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.Config.Categories.ContainsForBufCategory(p1) && buf.Config.CanBeDispersed)
			{
				num++;
			}
		}
		return num;
	}

	public void _0024jhC()
	{
		ListUsePool<ActorBufBase> listUsePool = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			buf._0024gl(p1: true);
			buf._0024hl();
			buf._0024Hl();
			if (buf._0024kl() || buf._0024Ol())
			{
				if (listUsePool == null)
				{
					listUsePool = _0024Px();
				}
				listUsePool.Add(buf);
			}
			else
			{
				buf._0024ll(1, p2: false);
			}
		}
		_0024AvA = m_env._0024Wed().FightCmdSequence;
		if (listUsePool == null)
		{
			return;
		}
		foreach (ActorBufBase item in listUsePool)
		{
			_0024KHC(item, p2: true);
		}
		listUsePool._0024if();
	}

	public void _0024JhC()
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
					listUsePool = _0024Px();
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
			_0024KHC(item, p2: true);
		}
		listUsePool._0024if();
	}

	public void _0024khC()
	{
		foreach (ActorBufBase item in _0024mx(BufSrcType.BattleAssist))
		{
			_0024hx(item);
		}
		List<IBufProvider> list = null;
		foreach (IBufProvider item2 in _0024Ml)
		{
			if (item2._0024joC() == BufSrcType.BattleAssist)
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
			_0024BOC(item3);
		}
	}

	public void _0024KhC()
	{
		List<IBufProvider> list = m_env._0024Ofd(m_owner as BattleActorChar);
		foreach (IBufProvider item in list)
		{
			_0024bOC(item);
		}
		foreach (IBufProvider item2 in list)
		{
			_0024Kx(item2);
		}
	}

	public List<ActorBufBase> _0024mx(BufSrcType p1)
	{
		List<ActorBufBase> list = null;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf.SrcType == p1)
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

	protected void _0024Mx(ActorBufBase p1)
	{
		_0024nx(p1);
		if (p1._0024VK() != BufFuncType.BufFuncType_Pack || !(p1 is ActorBufPack actorBufPack))
		{
			return;
		}
		foreach (ActorBufBase item in actorBufPack._0024pP())
		{
			_0024nx(item);
		}
	}

	private void _0024nx(ActorBufBase p1)
	{
		if (!m_bufList.Contains(p1))
		{
			return;
		}
		switch (p1.Config.DetachAction)
		{
		case BufLifeReachAction.BufLifeReachAction_AddBuffSelf:
		{
			foreach (int item in p1.Config.DetachActionParam)
			{
				_0024AHC(item, 1, -1, BufSrcType.BuffApply, m_owner as BattleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = p1.Config.DetachActionParam.get_Item(0);
			m_compBasicCtx._0024JGC(num);
			m_owner._0024OtC()._0024UAb(m_owner as BattleActorChar, num);
			m_owner._0024OtC()._0024mfd();
			break;
		}
		}
	}

	protected void _0024Nx(ActorBufBase p1, bool p2)
	{
		if (!m_bufList.Contains(p1) || p2)
		{
			return;
		}
		switch (p1.Config.AllDetachAction)
		{
		case BufLifeReachAction.BufLifeReachAction_AddBuffSelf:
		{
			foreach (int item in p1.Config.AllDetachActionParam)
			{
				BattleActorChar battleActorChar = p1._0024bl();
				if (battleActorChar == null)
				{
					battleActorChar = m_owner as BattleActorChar;
				}
				_0024AHC(item, 1, -1, BufSrcType.BuffApply, battleActorChar, null, null, null);
			}
			break;
		}
		case BufLifeReachAction.BufLifeReachAction_Morph:
		{
			int num = p1.Config.AllDetachActionParam.get_Item(0);
			m_compBasicCtx._0024JGC(num);
			m_owner._0024OtC()._0024UAb(m_owner as BattleActorChar, num);
			m_owner._0024OtC()._0024mfd();
			break;
		}
		}
	}

	private int _0024ox(int p1)
	{
		return m_compBasicCtx._0024cGC()._0024IIA(p1);
	}

	private void _0024Ox(int p1, int p2 = 1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024cGC();
		battleTeamBase._0024jIA(p1, p2);
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item._0024wgC() != m_compBasicCtx._0024wgC())
			{
				item._0024fHC(p1, p2, battleTeamBase._0024IIA(p1));
			}
		}
	}

	private bool _0024yQC(int p1)
	{
		return (_0024px() & (1 << p1)) != 0;
	}

	bool IPropertiesProvider._0024CoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yQC
		return this._0024yQC(p1);
	}

	private bool _0024YQC(PropertiesId p1)
	{
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024doC(p1))
			{
				return true;
			}
		}
		return false;
	}

	bool IPropertiesProvider._0024doC(PropertiesId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YQC
		return this._0024YQC(p1);
	}

	private int _0024zQC()
	{
		return _0024px();
	}

	int IPropertiesProvider._0024DoC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zQC
		return this._0024zQC();
	}

	private int _0024px()
	{
		if (!_0024Nl)
		{
			return _0024nl;
		}
		int num = 0;
		foreach (ActorBufBase buf in m_bufList)
		{
			num |= ((IPropertiesProvider)buf)._0024DoC();
		}
		_0024nl = num;
		_0024Nl = false;
		return num;
	}

	private bool _0024ZQC(PropertiesId p1, out Fix64 p2)
	{
		bool result = false;
		Dictionary<int, Fix64> dictionary = null;
		Dictionary<int, ActorBufPropertiesModifyCombatByOtherCharacterProperties> dictionary2 = null;
		p2 = Fix64.Zero;
		foreach (ActorBufBase buf in m_bufList)
		{
			Fix64 p3;
			if (buf is ActorBufPropertiesModifyCombatByOtherCharacterProperties actorBufPropertiesModifyCombatByOtherCharacterProperties && actorBufPropertiesModifyCombatByOtherCharacterProperties._0024FQ())
			{
				if (actorBufPropertiesModifyCombatByOtherCharacterProperties._0024EQ(p1, out p3))
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<int, Fix64>();
						dictionary2 = new Dictionary<int, ActorBufPropertiesModifyCombatByOtherCharacterProperties>();
					}
					int key = actorBufPropertiesModifyCombatByOtherCharacterProperties._0024wK();
					if (dictionary.TryGetValue(key, out var value))
					{
						dictionary.set_Item(key, value + p3);
					}
					else
					{
						dictionary.Add(key, p3);
						dictionary2.Add(key, actorBufPropertiesModifyCombatByOtherCharacterProperties);
					}
					result = true;
				}
			}
			else if (((IPropertiesProvider)buf)._0024eoC(p1, out p3))
			{
				p2 += p3;
				result = true;
			}
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, Fix64> item in dictionary)
			{
				p2 += dictionary2.get_Item(item.Key)._0024fQ(item.Value);
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024eoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZQC
		return this._0024ZQC(p1, out p2);
	}

	private bool _0024arC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MaxValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024EoC(p1, out Fix64 p3))
			{
				p2 = Formula._0024QF(p2, p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024EoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $arC
		return this._0024arC(p1, out p2);
	}

	private bool _0024ArC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.MinValue;
		bool flag = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024foC(p1, out Fix64 p3))
			{
				p2 = Formula._0024qF(p2, p3);
				flag = true;
			}
		}
		p2 = (flag ? p2 : Fix64.Zero);
		return flag;
	}

	bool IPropertiesProvider._0024foC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ArC
		return this._0024ArC(p1, out p2);
	}

	private bool _0024brC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024FoC(p1, out Fix64 p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024FoC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $brC
		return this._0024brC(p1, out p2);
	}

	private bool _0024BrC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.One;
		bool result = false;
		foreach (ActorBufBase buf in m_bufList)
		{
			if (((IPropertiesProvider)buf)._0024goC(p1, out Fix64 p3))
			{
				p2 *= p3;
				result = true;
			}
		}
		return result;
	}

	bool IPropertiesProvider._0024goC(PropertiesId p1, out Fix64 p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BrC
		return this._0024BrC(p1, out p2);
	}

	private void _0024crC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty += p1;
	}

	void IPropertiesProvider._0024GoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $crC
		this._0024crC(p1);
	}

	private void _0024CrC(Action<int> p1)
	{
		EventOnPropertiesGroupDirty -= p1;
	}

	void IPropertiesProvider._0024hoC(Action<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CrC
		this._0024CrC(p1);
	}

	public int _0024drC()
	{
		if (_0024ql <= 0)
		{
			_0024ql = 1;
		}
		return _0024ql++;
	}

	public void _0024DrC(ActorBufBase p1, int p2)
	{
		if (p1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				_0024DrC(item, p2);
			}
		}
		p1._0024AL(p2);
		m_env._0024PAb(m_owner as BattleActorBase, p1);
	}

	private List<BattleGrid> _0024erC()
	{
		if (m_compMap._0024EfC() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		if (battleActorBase == null)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		BattleGrid p = battleActorBase._0024oGC();
		IBattleActorEnv p2 = m_owner._0024OtC();
		foreach (ActorBufExtraFogVisualFieldRange item in _0024tW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (!item._0024WlC())
			{
				continue;
			}
			SkillFormType p3 = item._0024qO();
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p2, p, p3);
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

	List<BattleGrid> IBattleActorCompBufContainer._0024NrC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $erC
		return this._0024erC();
	}

	private bool _0024ErC()
	{
		if (m_compMap._0024EfC() != BattleFogVisualFieldRuleType.ModifyByBuf)
		{
			return false;
		}
		foreach (ActorBufExtraFogVisualFieldRange item in _0024tW<ActorBufExtraFogVisualFieldRange>(BufFuncType.BufFuncType_ExtraFogVisualFieldRange))
		{
			if (item._0024WlC())
			{
				return true;
			}
		}
		return false;
	}

	bool IBattleActorCompBufContainer._0024orC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ErC
		return this._0024ErC();
	}

	protected ListUsePool<ActorBufBase> _0024Px(int p1 = 1)
	{
		if (p1 <= 0)
		{
			return null;
		}
		return _0024Tl._0024Jf(p1);
	}

	public ActorBufBase _0024thC(ActorBufCreateAreaBySelfLocation p1)
	{
		foreach (ActorBufBase bufAreaApply in m_bufAreaApplys)
		{
			if (bufAreaApply._0024Cl() == p1)
			{
				return bufAreaApply;
			}
		}
		return null;
	}

	public void _0024ThC(ActorBufCreateAreaBySelfLocation p1)
	{
		foreach (ActorBufBase item in new List<ActorBufBase>(m_bufAreaApplys))
		{
			if (item._0024Cl() == p1)
			{
				_0024hx(item);
			}
		}
	}

	private void _0024qx()
	{
		_0024ul = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in _0024NhC<ActorBufCreateAreaBySelfLocation>(BufFuncType.BufFuncType_CreateAreaBySelfLocation))
			{
				_0024hx(item, p2: true);
			}
		}
		finally
		{
			_0024ul = false;
		}
	}

	public IEnumerable<ActorBufBase> _0024shC()
	{
		return m_bufAuras;
	}

	public IEnumerable<ActorBufBase> _0024ShC()
	{
		return m_bufAuraApplys;
	}

	public ActorBufBase _0024Qx(int p1)
	{
		foreach (ActorBufBase bufAuraApply in m_bufAuraApplys)
		{
			if (bufAuraApply._0024wK() == p1)
			{
				return bufAuraApply;
			}
		}
		return null;
	}

	private ActorBufBase _0024rx(int p1, BattleActorChar p2)
	{
		foreach (ActorBufBase bufAuraApply in m_bufAuraApplys)
		{
			if (bufAuraApply._0024wK() == p1 && bufAuraApply._0024bl() == p2)
			{
				return bufAuraApply;
			}
		}
		return null;
	}

	private ActorBufBase _0024frC(ActorBufAura p1)
	{
		if (!_0024UHC())
		{
			return null;
		}
		return _0024rx(p1._0024lK(), p1._0024al());
	}

	ActorBufBase IBattleActorBufContainer._0024uhC(ActorBufAura p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $frC
		return this._0024frC(p1);
	}

	public IEnumerable<ActorBufBase> _0024UhC()
	{
		return m_bufZocs;
	}

	public bool _0024uHC()
	{
		return m_bufAuras.Count > 0;
	}

	public bool _0024UHC()
	{
		return m_bufAuraApplys.Count > 0;
	}

	private List<BattleActorBase> _0024Rx(ActorBufAura p1)
	{
		if (!p1._0024WlC())
		{
			return EnumerableEmptyRefs.EmptyActorList;
		}
		return p1._0024IK();
	}

	public void _0024VHC()
	{
		foreach (ActorBufAura item in _0024shC() as List<ActorBufBase>)
		{
			if (item == null)
			{
				continue;
			}
			item._0024iK();
			List<BattleActorBase> list = item._0024NK();
			List<BattleActorBase> list2 = _0024Rx(item);
			foreach (BattleActorBase item2 in list)
			{
				if (item2._0024iGC() || list2.Contains(item2))
				{
					continue;
				}
				_0024Ul.Clear();
				_0024Ul.AddRange(item2._0024ShC());
				foreach (ActorBufBase item3 in _0024Ul)
				{
					if (item3 != null && item3._0024Cl() == item)
					{
						item2._0024bHC(item3);
					}
				}
			}
			foreach (BattleActorBase item4 in list2)
			{
				if (item4._0024uhC(item) == null)
				{
					item4._0024AHC(item._0024lK(), 1, -1, BufSrcType.AuraApply, (BattleActorChar)m_owner, null, null, item);
				}
			}
			item._0024nK(list2);
		}
		_0024Ul.Clear();
		foreach (ActorBufBase buf in m_bufList)
		{
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && buf._0024Cl()._0024al() != null && (buf._0024Cl()._0024al()._0024iGC() || buf._0024Cl()._0024al()._0024kkC()))
			{
				_0024Ul.Add(buf);
			}
			if (buf._0024Cl() != null && buf.SrcType == BufSrcType.AuraApply && !buf._0024Cl()._0024WlC())
			{
				_0024Ul.Add(buf);
			}
		}
		foreach (ActorBufBase item5 in _0024Ul)
		{
			_0024hx(item5);
		}
		_0024Ul.Clear();
	}

	public bool _0024wHC()
	{
		IEnumerable<ActorBufBase> enumerable = _0024shC();
		bool flag = false;
		foreach (ActorBufAura item in enumerable)
		{
			flag |= _0024sx(item);
		}
		return flag;
	}

	private bool _0024sx(ActorBufAura p1)
	{
		if (p1 == null)
		{
			return false;
		}
		bool result = false;
		List<BattleActorBase> list = p1._0024NK();
		if (list != null)
		{
			foreach (BattleActorBase item in list)
			{
				foreach (ActorBufBase item2 in new List<ActorBufBase>(item._0024ShC()))
				{
					if (item2._0024Cl() == p1)
					{
						item._0024bHC(item2);
						result = true;
					}
				}
			}
		}
		return result;
	}

	public bool _0024vhC()
	{
		return m_bufZocs.Count > 0;
	}

	public void _0024VhC(bool p1 = true)
	{
		if (p1)
		{
			_0024Sx();
		}
		foreach (ActorBufZoc item in _0024UhC())
		{
			item?._0024bv();
		}
	}

	private void _0024Sx()
	{
		foreach (ActorBufZoc item in _0024UhC())
		{
			_0024tx(item);
		}
	}

	private void _0024tx(ActorBufZoc p1)
	{
		foreach (BattleGrid item in p1._0024av())
		{
			foreach (ZocInfo item2 in item._0024TH())
			{
				if (item2.m_zocSrcBuf == p1)
				{
					item._0024UH(item2);
					break;
				}
			}
		}
		p1._0024Av();
	}

	public void _0024FrC(BattleEvent p1)
	{
		if (p1._0024bzA() != BattleEventType.BattleEventType_ActorShareHp)
		{
			return;
		}
		BattleEventActorShareHp battleEventActorShareHp = p1 as BattleEventActorShareHp;
		foreach (ActorBufActorShareHp item in _0024tW<ActorBufActorShareHp>(BufFuncType.BufFuncType_ActorShareHp))
		{
			item._0024FJ(battleEventActorShareHp.DamageInfo, battleEventActorShareHp.HealInfo);
		}
	}

	public Grid2D? _0024grC()
	{
		List<ActorBufCanGuardAttack> list = _0024tW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
		if (list.Count == 0)
		{
			return null;
		}
		return list.get_Item(0)._0024rL();
	}

	public List<BattleGrid> _0024GrC()
	{
		List<ActorBufCanGuardAttack> list = _0024tW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack);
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
			foreach (BattleGrid item2 in item._0024pLC())
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	public void _0024hrC()
	{
		foreach (ActorBufCanGuardAttack item in _0024tW<ActorBufCanGuardAttack>(BufFuncType.BufFuncType_CanGuardAttack))
		{
			_0024Ix(item._0024wK());
		}
	}
}
