using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabBasicPropertyProvider : CommonPropertiesProvider
{
	private int _0024rOb;

	private int _0024ROb;

	private ConfigDataCharPropertiesTemplate _0024sOb;

	public void _0024aHc(int _1, int _1)
	{
		if (_0024rOb == _1 && _0024ROb == _1)
		{
			return;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			if (configDataCharacterInfo != null && configDataCharacterInfo.PropertiesTemplateGroupIds.Count != 0)
			{
				_0024rOb = _1;
				_0024ROb = _1;
				_0024sOb = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
				_0024AHc();
			}
		}
	}

	private void _0024AHc()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024bHc();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024bHc()
	{
		_0024rbb();
		_0024Pbb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024ROb
		});
		_0024sOb.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			_0024Pbb(new CommonPropertyInfo
			{
				Id = commonPropertyInfo.Id,
				Value = commonPropertyInfo.Value
			});
		});
		_0024pbb();
	}
}
