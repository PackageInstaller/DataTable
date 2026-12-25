using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStarPropertiesProvider : CommonPropertiesProvider
{
	private int _0024yW;

	private int _0024YW;

	private int _0024zW;

	private ConfigDataCharPropertiesTemplate _0024ZW;

	private readonly List<int> _0024ax = new List<int>();

	public void _0024iBb(int p1, int p2, int p3)
	{
		_0024yW = p1;
		_0024YW = p2;
		_0024zW = p3;
		_0024ZW = _0024KBb(p2, p3);
		if (_0024ZW != null)
		{
			_0024kBb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	public void _0024IBb(int p1)
	{
		if (_0024YW != p1)
		{
			_0024YW = p1;
			_0024JBb();
		}
	}

	public void _0024jBb(int p1)
	{
		if (_0024zW != p1)
		{
			_0024zW = p1;
			_0024JBb();
		}
	}

	private void _0024JBb()
	{
		ConfigDataCharPropertiesTemplate configDataCharPropertiesTemplate = _0024KBb(_0024YW, _0024zW);
		if (!configDataCharPropertiesTemplate.Equals(_0024ZW))
		{
			_0024ZW = configDataCharPropertiesTemplate;
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
			_0024kBb();
			if (EventOnPropertiesGroupDirty != null)
			{
				EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
			}
		}
	}

	private void _0024kBb()
	{
		_0024wBb();
		_0024ZW.PropertiesList.ForEach((CommonPropertyInfo p1) =>
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = p1.Id,
				Value = p1.Value
			});
		});
		_0024uBb();
	}

	private ConfigDataCharPropertiesTemplate _0024KBb(int p1, int p2)
	{
		return CharPropertiesTemplateHelper.GetPropertiesTemplate(_0024lBb(), p2);
	}

	private int _0024lBb()
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_0024yW);
		if (configDataCharacterInfo == null)
		{
			return -1;
		}
		if (_0024ax.Count > 0)
		{
			return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(_0024ax, _0024YW);
		}
		return CharPropertiesTemplateHelper.GetPropertiesTemplateGroupId(configDataCharacterInfo.PropertiesTemplateGroupIds, _0024YW);
	}

	public void _0024LBb(List<int> p1)
	{
		_0024ax.Clear();
		if (p1 != null && p1.Count > 0)
		{
			_0024ax.AddRange(p1);
		}
		_0024JBb();
	}
}
