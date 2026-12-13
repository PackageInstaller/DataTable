using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarPropertiesProvider : CommonPropertiesProvider
{
	private int _0024EW;

	private int _0024fW;

	private int _0024FW;

	private ConfigDataCharPropertiesTemplate _0024gW;

	private readonly List<int> _0024GW = new List<int>();

	public void _0024Bbb(int _1, int _1, int _1)
	{
		_0024EW = _1;
		_0024fW = _1;
		_0024FW = _1;
		_0024gW = _0024ebb(_1, _1);
		if (_0024gW != null)
		{
			_0024Dbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	public void _0024cbb(int _1)
	{
		if (_0024fW != _1)
		{
			_0024fW = _1;
			_0024dbb();
		}
	}

	public void _0024Cbb(int _1)
	{
		if (_0024FW != _1)
		{
			_0024FW = _1;
			_0024dbb();
		}
	}

	private void _0024dbb()
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = _0024ebb(_0024fW, _0024FW);
		if (!configDataCharPropertiesTemplate.Equals(_0024gW))
		{
			_0024gW = configDataCharPropertiesTemplate;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024Dbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024Dbb()
	{
		_0024Pbb();
		_0024gW.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024Nbb();
	}

	private ConfigDataCharPropertiesTemplate _0024ebb(int _1, int _1)
	{
		return CharPropertiesTemplateHelper.GetPropertiesTemplate(_0024Ebb(), _1);
	}

	private int _0024Ebb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024EW);
		if (configDataCharacterInfo == null)
		{
			return -1;
		}
		if (_0024GW.Count > 0)
		{
			return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(_0024GW, _0024fW);
		}
		return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(configDataCharacterInfo.PropertiesTemplateGroupIds, _0024fW);
	}

	public void _0024fbb(List<int> _1)
	{
		_0024GW.Clear();
		if (_1 != null && _1.Count > 0)
		{
			_0024GW.AddRange(_1);
		}
		_0024dbb();
	}
}
