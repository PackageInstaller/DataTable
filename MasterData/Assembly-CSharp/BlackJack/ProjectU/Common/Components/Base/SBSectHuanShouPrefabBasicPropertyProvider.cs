using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabBasicPropertyProvider : CommonPropertiesProvider
{
	private int _0024Qmb;

	private int _0024rmb;

	private ConfigDataCharPropertiesTemplate _0024Rmb;

	public void _0024Afc(int _1, int _1)
	{
		if (_0024Qmb == _1 && _0024rmb == _1)
		{
			return;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			if (configDataCharacterInfo != null && configDataCharacterInfo.PropertiesTemplateGroupIds.Count != 0)
			{
				_0024Qmb = _1;
				_0024rmb = _1;
				_0024Rmb = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
				_0024bfc();
			}
		}
	}

	private void _0024bfc()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024Bfc();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024Bfc()
	{
		_0024Pbb();
		_0024obb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024rmb
		});
		_0024Rmb.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024obb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024Nbb();
	}
}
