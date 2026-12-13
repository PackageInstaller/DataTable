using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompFaBao : ActorCompPropertiesProvider, ICommonActorCompFaBao, ICommonActorComp, ICommonActorFaBao, ICommonActorFaBaoBasic, ICommonActorFaBaoForge, ICommonActorFaBaoSoul, IBufProvider
{
	private FaBaoLevelPropertiesProvider _0024GJ;

	private Dictionary<int, CommonPropertiesProvider> _0024hJ = new Dictionary<int, CommonPropertiesProvider>();

	private Dictionary<int, CommonPropertiesProvider> _0024HJ = new Dictionary<int, CommonPropertiesProvider>();

	private readonly ICommonActorFaBaoDataContainer _0024iJ;

	public CommonActorCompFaBao(ICommonActorCompOwner _1, ICommonActorFaBaoDataContainer _1)
		: base(_1)
	{
		_0024iJ = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		if (_0024VjC() > 0)
		{
			_0024nv();
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024QjC()
	{
		return _0024iJ._0024hNC();
	}

	public void _0024rjC()
	{
		_0024nv();
	}

	public void _0024RjC(int _1)
	{
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = _0024iJ._0024hNC().GetLevelInfo(_0024VjC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById.PropertiesList.Count != 0)
		{
			SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfoById.PropertiesList);
			_0024hJ.Add(_1, simplePropertiesProvider);
			_0024BJC(simplePropertiesProvider);
		}
	}

	public void _0024sjC(int _1)
	{
		_0024ov(_1);
	}

	public void _0024SjC(int _1)
	{
		if (!_0024YjC(_1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024hNC().GetSoulSlotInfoById(_1);
		if (!_0024iJ._0024kNC(_1, out var _2, out var _3) || soulSlotInfoById == null)
		{
			return;
		}
		switch (_3)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
		{
			ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(_2.PointLevel);
			if (pointLevelInfo != null)
			{
				if (_0024HJ.TryGetValue(_1, out var value2))
				{
					_0024HJ.Remove(_1);
					_0024cJC(value2);
				}
				if (pointLevelInfo.PointPropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider2 = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
					_0024HJ.Add(_1, simplePropertiesProvider2);
					_0024BJC(simplePropertiesProvider2);
				}
			}
			break;
		}
		case FaBaoSoulType.FaBaoSoulType_Linbao:
		{
			if (_2.LinbaoId <= 0)
			{
				break;
			}
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null)
			{
				if (_0024HJ.TryGetValue(_1, out var value))
				{
					_0024HJ.Remove(_1);
					_0024cJC(value);
				}
				if (configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
					_0024HJ.Add(_1, simplePropertiesProvider);
					_0024BJC(simplePropertiesProvider);
				}
			}
			break;
		}
		}
	}

	public void _0024tjC(int _1, int _1)
	{
		if (!_0024YjC(_1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024hNC().GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null || !_0024iJ._0024kNC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Point || _2.PointLevel != _1)
		{
			return;
		}
		ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(_2.PointLevel);
		if (pointLevelInfo != null)
		{
			if (_0024HJ.TryGetValue(_1, out var value))
			{
				_0024HJ.Remove(_1);
				_0024cJC(value);
			}
			if (pointLevelInfo.PointPropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024BJC(simplePropertiesProvider);
			}
		}
	}

	public void _0024TjC(int _1, int _1, int _1)
	{
		if (!_0024YjC(_1) || _0024iJ._0024hNC().GetSoulSlotInfoById(_1) == null || !_0024iJ._0024kNC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return;
		}
		if (_0024HJ.TryGetValue(_1, out var value))
		{
			_0024HJ.Remove(_1);
			_0024cJC(value);
		}
		if (_2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024BJC(simplePropertiesProvider);
			}
		}
	}

	public void _0024ujC(int _1, int _1, int _1)
	{
		if (!_0024YjC(_1) || _0024iJ._0024hNC().GetSoulSlotInfoById(_1) == null || !_0024iJ._0024kNC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Linbao || _2.LinbaoHandBookId != _1)
		{
			return;
		}
		if (_0024HJ.TryGetValue(_1, out var value))
		{
			_0024HJ.Remove(_1);
			_0024cJC(value);
		}
		if (_2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024BJC(simplePropertiesProvider);
			}
		}
	}

	public void _0024UjC()
	{
		if (_0024wjC())
		{
			_0024Nv();
		}
	}

	public int _0024vjC()
	{
		return _0024iJ._0024HNC();
	}

	public int _0024VjC()
	{
		return _0024iJ._0024INC();
	}

	public bool _0024wjC()
	{
		return _0024iJ._0024iNC();
	}

	public bool _0024WjC(int _1)
	{
		if (!_0024wjC())
		{
			return false;
		}
		return _0024iJ._0024jNC(_1);
	}

	public FaBaoForgeSlotInfo _0024xjC(int _1)
	{
		if (!_0024wjC())
		{
			return null;
		}
		return _0024iJ._0024JNC(_1);
	}

	public bool _0024XjC(out ConfigDataSkillInfo _1, out ConfigDataFaBaoSkillInfo _1)
	{
		_1 = null;
		_1 = null;
		if (!_0024wjC())
		{
			return false;
		}
		int num = _0024iJ._0024INC();
		ConfigDataFaBaoLevelInfo levelInfo = _0024iJ._0024hNC().GetLevelInfo(num);
		if (levelInfo == null)
		{
			return false;
		}
		_1 = levelInfo.SkillInfo;
		_1 = levelInfo.FaBaoSkillExt;
		return true;
	}

	public int _0024yjC()
	{
		if (!_0024wjC())
		{
			return 0;
		}
		int num = _0024iJ._0024INC();
		return _0024iJ._0024hNC().GetLevelInfo(num)?.CarrySlotRatio ?? 0;
	}

	public bool _0024YjC(int _1)
	{
		if (!_0024iJ._0024kNC(_1, out var _2, out var _))
		{
			return false;
		}
		return _2.Unlock;
	}

	public bool _0024zjC(int _1, out FaBaoSoulType _1)
	{
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024hNC().GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		_1 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoSoulSlotInfo _0024ZjC(int _1, out FaBaoSoulType _1)
	{
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024iJ._0024kNC(_1, out var _2, out _1))
		{
			return null;
		}
		return _2;
	}

	public bool _0024aJC(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024hNC().GetSoulSlotInfoById(_1);
		if (!_0024iJ._0024kNC(_1, out var _2, out var _3) || soulSlotInfoById == null || _3 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return false;
		}
		if (!_2.Unlock)
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(_2.PointLevel);
		if (pointLevelInfo == null)
		{
			return false;
		}
		_1 = pointLevelInfo.PointAssistId;
		return true;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.FaBao;
	}

	public IEnumerable<int> _0024OIC()
	{
		List<int> list = new List<int>();
		if (!_0024wjC())
		{
			return list;
		}
		foreach (int soulSlot in _0024iJ._0024hNC().SoulSlots)
		{
			_0024Mv(soulSlot, list);
		}
		return list;
	}

	protected void _0024Mv(int _1, List<int> _1)
	{
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024hNC().GetSoulSlotInfoById(_1);
		if (_0024iJ._0024kNC(_1, out var _2, out var _3) && soulSlotInfoById != null && _3 == FaBaoSoulType.FaBaoSoulType_Linbao && _2.Unlock && _2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.BufIds.Count > 0)
			{
				_1.AddRange(configDataFaBaoLinbaoInfo.BufIds);
			}
		}
	}

	protected void _0024nv()
	{
		_0024AJC();
		_0024GJ = new FaBaoLevelPropertiesProvider(_0024iJ._0024HNC(), _0024iJ._0024INC());
		_0024BJC(_0024GJ);
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in _0024iJ._0024hNC().GetLevelInfo(_0024VjC()).ForgeSlotInfos)
		{
			if (_0024iJ._0024jNC(forgeSlotInfo.ID) && forgeSlotInfo.PropertiesList.Count != 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfo.PropertiesList);
				_0024hJ.Add(forgeSlotInfo.ID, simplePropertiesProvider);
				_0024BJC(simplePropertiesProvider);
			}
		}
		foreach (int soulSlot in _0024iJ._0024hNC().SoulSlots)
		{
			_0024SjC(soulSlot);
		}
	}

	protected void _0024Nv()
	{
		_0024bJC();
	}

	protected virtual void _0024AJC()
	{
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024pcd()._0024gjC(this);
	}

	protected virtual void _0024bJC()
	{
		m_owner._0024Ocd()._0024ZJC(this);
		m_owner._0024pcd()._0024GjC(this);
	}

	protected virtual void _0024BJC(IPropertiesProvider _1)
	{
		_0024PV(_1);
	}

	protected virtual void _0024cJC(IPropertiesProvider _1)
	{
		_0024qV(_1);
	}

	protected void _0024ov(int _1)
	{
		foreach (CommonPropertiesProvider value in _0024hJ.Values)
		{
			_0024cJC(value);
		}
		_0024hJ.Clear();
		_0024GJ._0024Tbb(_1);
	}
}
