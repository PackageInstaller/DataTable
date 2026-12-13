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

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		if (_0024sNC() > 0)
		{
			_0024Mv();
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024nNC()
	{
		return _0024iJ._0024esC();
	}

	public void _0024NNC()
	{
		_0024Mv();
	}

	public void _0024oNC(int _1)
	{
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = _0024iJ._0024esC().GetLevelInfo(_0024sNC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById.PropertiesList.Count != 0)
		{
			SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfoById.PropertiesList);
			_0024hJ.Add(_1, simplePropertiesProvider);
			_0024yNC(simplePropertiesProvider);
		}
	}

	public void _0024ONC(int _1)
	{
		_0024Nv(_1);
	}

	public void _0024pNC(int _1)
	{
		if (!_0024vNC(_1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024esC().GetSoulSlotInfoById(_1);
		if (!_0024iJ._0024hsC(_1, out var _2, out var _3) || soulSlotInfoById == null)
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
					_0024YNC(value2);
				}
				if (pointLevelInfo.PointPropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider2 = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
					_0024HJ.Add(_1, simplePropertiesProvider2);
					_0024yNC(simplePropertiesProvider2);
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
					_0024YNC(value);
				}
				if (configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
					_0024HJ.Add(_1, simplePropertiesProvider);
					_0024yNC(simplePropertiesProvider);
				}
			}
			break;
		}
		}
	}

	public void _0024PNC(int _1, int _1)
	{
		if (!_0024vNC(_1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024esC().GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null || !_0024iJ._0024hsC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Point || _2.PointLevel != _1)
		{
			return;
		}
		ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(_2.PointLevel);
		if (pointLevelInfo != null)
		{
			if (_0024HJ.TryGetValue(_1, out var value))
			{
				_0024HJ.Remove(_1);
				_0024YNC(value);
			}
			if (pointLevelInfo.PointPropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024yNC(simplePropertiesProvider);
			}
		}
	}

	public void _0024qNC(int _1, int _1, int _1)
	{
		if (!_0024vNC(_1) || _0024iJ._0024esC().GetSoulSlotInfoById(_1) == null || !_0024iJ._0024hsC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return;
		}
		if (_0024HJ.TryGetValue(_1, out var value))
		{
			_0024HJ.Remove(_1);
			_0024YNC(value);
		}
		if (_2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024yNC(simplePropertiesProvider);
			}
		}
	}

	public void _0024QNC(int _1, int _1, int _1)
	{
		if (!_0024vNC(_1) || _0024iJ._0024esC().GetSoulSlotInfoById(_1) == null || !_0024iJ._0024hsC(_1, out var _2, out var _3) || _3 != FaBaoSoulType.FaBaoSoulType_Linbao || _2.LinbaoHandBookId != _1)
		{
			return;
		}
		if (_0024HJ.TryGetValue(_1, out var value))
		{
			_0024HJ.Remove(_1);
			_0024YNC(value);
		}
		if (_2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024HJ.Add(_1, simplePropertiesProvider);
				_0024yNC(simplePropertiesProvider);
			}
		}
	}

	public void _0024rNC()
	{
		if (_0024SNC())
		{
			_0024nv();
		}
	}

	public int _0024RNC()
	{
		return _0024iJ._0024EsC();
	}

	public int _0024sNC()
	{
		return _0024iJ._0024FsC();
	}

	public bool _0024SNC()
	{
		return _0024iJ._0024fsC();
	}

	public bool _0024tNC(int _1)
	{
		if (!_0024SNC())
		{
			return false;
		}
		return _0024iJ._0024gsC(_1);
	}

	public FaBaoForgeSlotInfo _0024TNC(int _1)
	{
		if (!_0024SNC())
		{
			return null;
		}
		return _0024iJ._0024GsC(_1);
	}

	public bool _0024uNC(out ConfigDataSkillInfo _1, out ConfigDataFaBaoSkillInfo _1)
	{
		_1 = null;
		_1 = null;
		if (!_0024SNC())
		{
			return false;
		}
		int num = _0024iJ._0024FsC();
		ConfigDataFaBaoLevelInfo levelInfo = _0024iJ._0024esC().GetLevelInfo(num);
		if (levelInfo == null)
		{
			return false;
		}
		_1 = levelInfo.SkillInfo;
		_1 = levelInfo.FaBaoSkillExt;
		return true;
	}

	public int _0024UNC()
	{
		if (!_0024SNC())
		{
			return 0;
		}
		int num = _0024iJ._0024FsC();
		return _0024iJ._0024esC().GetLevelInfo(num)?.CarrySlotRatio ?? 0;
	}

	public bool _0024vNC(int _1)
	{
		if (!_0024iJ._0024hsC(_1, out var _2, out var _))
		{
			return false;
		}
		return _2.Unlock;
	}

	public bool _0024VNC(int _1, out FaBaoSoulType _1)
	{
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024esC().GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		_1 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoSoulSlotInfo _0024wNC(int _1, out FaBaoSoulType _1)
	{
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024iJ._0024hsC(_1, out var _2, out _1))
		{
			return null;
		}
		return _2;
	}

	public bool _0024WNC(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024esC().GetSoulSlotInfoById(_1);
		if (!_0024iJ._0024hsC(_1, out var _2, out var _3) || soulSlotInfoById == null || _3 != FaBaoSoulType.FaBaoSoulType_Point)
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

	public BufSrcType _0024KnC()
	{
		return BufSrcType.FaBao;
	}

	public IEnumerable<int> _0024lnC()
	{
		List<int> list = new List<int>();
		if (!_0024SNC())
		{
			return list;
		}
		foreach (int soulSlot in _0024iJ._0024esC().SoulSlots)
		{
			_0024mv(soulSlot, list);
		}
		return list;
	}

	protected void _0024mv(int _1, List<int> _1)
	{
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024iJ._0024esC().GetSoulSlotInfoById(_1);
		if (_0024iJ._0024hsC(_1, out var _2, out var _3) && soulSlotInfoById != null && _3 == FaBaoSoulType.FaBaoSoulType_Linbao && _2.Unlock && _2.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.BufIds.Count > 0)
			{
				_1.AddRange(configDataFaBaoLinbaoInfo.BufIds);
			}
		}
	}

	protected void _0024Mv()
	{
		_0024xNC();
		_0024GJ = new FaBaoLevelPropertiesProvider(_0024iJ._0024EsC(), _0024iJ._0024FsC());
		_0024yNC(_0024GJ);
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in _0024iJ._0024esC().GetLevelInfo(_0024sNC()).ForgeSlotInfos)
		{
			if (_0024iJ._0024gsC(forgeSlotInfo.ID) && forgeSlotInfo.PropertiesList.Count != 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfo.PropertiesList);
				_0024hJ.Add(forgeSlotInfo.ID, simplePropertiesProvider);
				_0024yNC(simplePropertiesProvider);
			}
		}
		foreach (int soulSlot in _0024iJ._0024esC().SoulSlots)
		{
			_0024pNC(soulSlot);
		}
	}

	protected void _0024nv()
	{
		_0024XNC();
	}

	protected virtual void _0024xNC()
	{
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024rGd()._0024CNC(this);
	}

	protected virtual void _0024XNC()
	{
		m_owner._0024QGd()._0024woC(this);
		m_owner._0024rGd()._0024dNC(this);
	}

	protected virtual void _0024yNC(IPropertiesProvider _1)
	{
		_0024pV(_1);
	}

	protected virtual void _0024YNC(IPropertiesProvider _1)
	{
		_0024PV(_1);
	}

	protected void _0024Nv(int _1)
	{
		foreach (CommonPropertiesProvider value in _0024hJ.Values)
		{
			_0024YNC(value);
		}
		_0024hJ.Clear();
		_0024GJ._0024vbb(_1);
	}
}
