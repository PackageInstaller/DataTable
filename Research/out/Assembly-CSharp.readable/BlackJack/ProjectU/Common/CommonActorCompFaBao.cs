using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompFaBao : ActorCompPropertiesProvider, ICommonActorCompFaBao, ICommonActorComp, ICommonActorFaBao, ICommonActorFaBaoBasic, ICommonActorFaBaoForge, ICommonActorFaBaoSoul, IBufProvider
{
	private FaBaoLevelPropertiesProvider _0024hJ;

	private Dictionary<int, CommonPropertiesProvider> _0024HJ = new Dictionary<int, CommonPropertiesProvider>();

	private Dictionary<int, CommonPropertiesProvider> _0024iJ = new Dictionary<int, CommonPropertiesProvider>();

	private readonly ICommonActorFaBaoDataContainer _0024IJ;

	public CommonActorCompFaBao(ICommonActorCompOwner p1, ICommonActorFaBaoDataContainer p2)
		: base(p1)
	{
		_0024IJ = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		if (_0024QOC() > 0)
		{
			_0024ov();
		}
		return true;
	}

	public ConfigDataFaBaoInfo _0024LOC()
	{
		return _0024IJ._0024CtC();
	}

	public void _0024mOC()
	{
		_0024ov();
	}

	public void _0024MOC(int p1)
	{
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = _0024IJ._0024CtC().GetLevelInfo(_0024QOC()).GetForgeSlotInfoById(p1);
		if (forgeSlotInfoById.PropertiesList.Count != 0)
		{
			SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfoById.PropertiesList);
			_0024HJ.Add(p1, simplePropertiesProvider);
			_0024WOC(simplePropertiesProvider);
		}
	}

	public void _0024nOC(int p1)
	{
		_0024pv(p1);
	}

	public void _0024NOC(int p1)
	{
		if (!_0024TOC(p1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024IJ._0024CtC().GetSoulSlotInfoById(p1);
		if (!_0024IJ._0024FtC(p1, out var p2, out var p3) || soulSlotInfoById == null)
		{
			return;
		}
		switch (p3)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
		{
			ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(p2.PointLevel);
			if (pointLevelInfo != null)
			{
				if (_0024iJ.TryGetValue(p1, out var value2))
				{
					_0024iJ.Remove(p1);
					_0024xOC(value2);
				}
				if (pointLevelInfo.PointPropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider2 = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
					_0024iJ.Add(p1, simplePropertiesProvider2);
					_0024WOC(simplePropertiesProvider2);
				}
			}
			break;
		}
		case FaBaoSoulType.FaBaoSoulType_Linbao:
		{
			if (p2.LinbaoId <= 0)
			{
				break;
			}
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p2.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null)
			{
				if (_0024iJ.TryGetValue(p1, out var value))
				{
					_0024iJ.Remove(p1);
					_0024xOC(value);
				}
				if (configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
				{
					SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
					_0024iJ.Add(p1, simplePropertiesProvider);
					_0024WOC(simplePropertiesProvider);
				}
			}
			break;
		}
		}
	}

	public void _0024oOC(int p1, int p2)
	{
		if (!_0024TOC(p1))
		{
			return;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024IJ._0024CtC().GetSoulSlotInfoById(p1);
		if (soulSlotInfoById == null || !_0024IJ._0024FtC(p1, out var p3, out var p4) || p4 != FaBaoSoulType.FaBaoSoulType_Point || p3.PointLevel != p2)
		{
			return;
		}
		ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(p3.PointLevel);
		if (pointLevelInfo != null)
		{
			if (_0024iJ.TryGetValue(p1, out var value))
			{
				_0024iJ.Remove(p1);
				_0024xOC(value);
			}
			if (pointLevelInfo.PointPropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(pointLevelInfo.PointPropertiesList);
				_0024iJ.Add(p1, simplePropertiesProvider);
				_0024WOC(simplePropertiesProvider);
			}
		}
	}

	public void _0024OOC(int p1, int p2, int p3)
	{
		if (!_0024TOC(p1) || _0024IJ._0024CtC().GetSoulSlotInfoById(p1) == null || !_0024IJ._0024FtC(p1, out var p4, out var p5) || p5 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			return;
		}
		if (_0024iJ.TryGetValue(p1, out var value))
		{
			_0024iJ.Remove(p1);
			_0024xOC(value);
		}
		if (p4.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p4.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024iJ.Add(p1, simplePropertiesProvider);
				_0024WOC(simplePropertiesProvider);
			}
		}
	}

	public void _0024pOC(int p1, int p2, int p3)
	{
		if (!_0024TOC(p1) || _0024IJ._0024CtC().GetSoulSlotInfoById(p1) == null || !_0024IJ._0024FtC(p1, out var p4, out var p5) || p5 != FaBaoSoulType.FaBaoSoulType_Linbao || p4.LinbaoHandBookId != p2)
		{
			return;
		}
		if (_0024iJ.TryGetValue(p1, out var value))
		{
			_0024iJ.Remove(p1);
			_0024xOC(value);
		}
		if (p4.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p4.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.PropertiesList.Count > 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(configDataFaBaoLinbaoInfo.PropertiesList);
				_0024iJ.Add(p1, simplePropertiesProvider);
				_0024WOC(simplePropertiesProvider);
			}
		}
	}

	public void _0024POC()
	{
		if (_0024rOC())
		{
			_0024Ov();
		}
	}

	public int _0024qOC()
	{
		return _0024IJ._0024dtC();
	}

	public int _0024QOC()
	{
		return _0024IJ._0024etC();
	}

	public bool _0024rOC()
	{
		return _0024IJ._0024DtC();
	}

	public bool _0024ROC(int p1)
	{
		if (!_0024rOC())
		{
			return false;
		}
		return _0024IJ._0024EtC(p1);
	}

	public FaBaoForgeSlotInfo _0024sOC(int p1)
	{
		if (!_0024rOC())
		{
			return null;
		}
		return _0024IJ._0024ftC(p1);
	}

	public bool _0024SOC(out ConfigDataSkillInfo p1, out ConfigDataFaBaoSkillInfo p2)
	{
		p1 = null;
		p2 = null;
		if (!_0024rOC())
		{
			return false;
		}
		int p3 = _0024IJ._0024etC();
		ConfigDataFaBaoLevelInfo levelInfo = _0024IJ._0024CtC().GetLevelInfo(p3);
		if (levelInfo == null)
		{
			return false;
		}
		p1 = levelInfo.SkillInfo;
		p2 = levelInfo.FaBaoSkillExt;
		return true;
	}

	public int _0024tOC()
	{
		if (!_0024rOC())
		{
			return 0;
		}
		int p = _0024IJ._0024etC();
		return _0024IJ._0024CtC().GetLevelInfo(p)?.CarrySlotRatio ?? 0;
	}

	public bool _0024TOC(int p1)
	{
		if (!_0024IJ._0024FtC(p1, out var p2, out var _))
		{
			return false;
		}
		return p2.Unlock;
	}

	public bool _0024uOC(int p1, out FaBaoSoulType p2)
	{
		p2 = FaBaoSoulType.FaBaoSoulType_Linbao;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024IJ._0024CtC().GetSoulSlotInfoById(p1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		p2 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoSoulSlotInfo _0024UOC(int p1, out FaBaoSoulType p2)
	{
		p2 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024IJ._0024FtC(p1, out var p3, out p2))
		{
			return null;
		}
		return p3;
	}

	public bool _0024vOC(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024IJ._0024CtC().GetSoulSlotInfoById(p1);
		if (!_0024IJ._0024FtC(p1, out var p3, out var p4) || soulSlotInfoById == null || p4 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			return false;
		}
		if (!p3.Unlock)
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotExtInfo pointLevelInfo = soulSlotInfoById.GetPointLevelInfo(p3.PointLevel);
		if (pointLevelInfo == null)
		{
			return false;
		}
		p2 = pointLevelInfo.PointAssistId;
		return true;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.FaBao;
	}

	public IEnumerable<int> _0024JoC()
	{
		List<int> list = new List<int>();
		if (!_0024rOC())
		{
			return list;
		}
		foreach (int soulSlot in _0024IJ._0024CtC().SoulSlots)
		{
			_0024Nv(soulSlot, list);
		}
		return list;
	}

	protected void _0024Nv(int p1, List<int> p2)
	{
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024IJ._0024CtC().GetSoulSlotInfoById(p1);
		if (_0024IJ._0024FtC(p1, out var p3, out var p4) && soulSlotInfoById != null && p4 == FaBaoSoulType.FaBaoSoulType_Linbao && p3.Unlock && p3.LinbaoId > 0)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p3.LinbaoId);
			if (configDataFaBaoLinbaoInfo != null && configDataFaBaoLinbaoInfo.BufIds.Count > 0)
			{
				p2.AddRange(configDataFaBaoLinbaoInfo.BufIds);
			}
		}
	}

	protected void _0024ov()
	{
		_0024VOC();
		_0024hJ = new FaBaoLevelPropertiesProvider(_0024IJ._0024dtC(), _0024IJ._0024etC());
		_0024WOC(_0024hJ);
		foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in _0024IJ._0024CtC().GetLevelInfo(_0024QOC()).ForgeSlotInfos)
		{
			if (_0024IJ._0024EtC(forgeSlotInfo.ID) && forgeSlotInfo.PropertiesList.Count != 0)
			{
				SimplePropertiesProvider simplePropertiesProvider = new SimplePropertiesProvider(forgeSlotInfo.PropertiesList);
				_0024HJ.Add(forgeSlotInfo.ID, simplePropertiesProvider);
				_0024WOC(simplePropertiesProvider);
			}
		}
		foreach (int soulSlot in _0024IJ._0024CtC().SoulSlots)
		{
			_0024NOC(soulSlot);
		}
	}

	protected void _0024Ov()
	{
		_0024wOC();
	}

	protected virtual void _0024VOC()
	{
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024tHd()._0024bOC(this);
	}

	protected virtual void _0024wOC()
	{
		m_owner._0024SHd()._0024UpC(this);
		m_owner._0024tHd()._0024BOC(this);
	}

	protected virtual void _0024WOC(IPropertiesProvider p1)
	{
		_0024QV(p1);
	}

	protected virtual void _0024xOC(IPropertiesProvider p1)
	{
		_0024rV(p1);
	}

	protected void _0024pv(int p1)
	{
		foreach (CommonPropertiesProvider value in _0024HJ.Values)
		{
			_0024xOC(value);
		}
		_0024HJ.Clear();
		_0024hJ._0024acb(p1);
	}
}
