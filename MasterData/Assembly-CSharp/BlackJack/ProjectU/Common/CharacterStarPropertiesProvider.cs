using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarPropertiesProvider : CommonPropertiesProvider
{
	private int _0024HW;

	private int _0024iW;

	private int _0024IW;

	private ConfigDataCharPropertiesTemplate _0024jW;

	private readonly List<int> _0024JW = new List<int>();

	public void _0024dbb(int _1, int _1, int _1)
	{
		_0024HW = _1;
		_0024iW = _1;
		_0024IW = _1;
		_0024jW = _0024Fbb(_1, _1);
		if (_0024jW != null)
		{
			_0024fbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	public void _0024Dbb(int _1)
	{
		if (_0024iW != _1)
		{
			_0024iW = _1;
			_0024Ebb();
		}
	}

	public void _0024ebb(int _1)
	{
		if (_0024IW != _1)
		{
			_0024IW = _1;
			_0024Ebb();
		}
	}

	private void _0024Ebb()
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = _0024Fbb(_0024iW, _0024IW);
		if (!configDataCharPropertiesTemplate.Equals(_0024jW))
		{
			_0024jW = configDataCharPropertiesTemplate;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024fbb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024fbb()
	{
		_0024rbb();
		_0024jW.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024pbb();
	}

	private ConfigDataCharPropertiesTemplate _0024Fbb(int _1, int _1)
	{
		return CharPropertiesTemplateHelper.GetPropertiesTemplate(_0024gbb(), _1);
	}

	private int _0024gbb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024HW);
		if (configDataCharacterInfo == null)
		{
			return -1;
		}
		if (_0024JW.Count > 0)
		{
			return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(_0024JW, _0024iW);
		}
		return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(configDataCharacterInfo.PropertiesTemplateGroupIds, _0024iW);
	}

	public void _0024Gbb(List<int> _1)
	{
		_0024JW.Clear();
		if (_1 != null && _1.Count > 0)
		{
			_0024JW.AddRange(_1);
		}
		_0024Ebb();
	}
}
