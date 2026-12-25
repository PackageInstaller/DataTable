using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SBSectHuanShouPrefabBasicPropertyProvider : CommonPropertiesProvider
{
	private int _0024Opb;

	private int _0024ppb;

	private ConfigDataCharPropertiesTemplate _0024Ppb;

	public void _0024oic(int p1, int p2)
	{
		if (_0024Opb == p1 && _0024ppb == p2)
		{
			return;
		}
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p1);
		if (configDataSBSectHuanShouBaseInfo != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
			if (configDataCharacterInfo != null && configDataCharacterInfo.PropertiesTemplateGroupIds.Count != 0)
			{
				_0024Opb = p1;
				_0024ppb = p2;
				_0024Ppb = ConfigDataLoader.Instance.GetConfigDataCharPropertiesTemplate(configDataCharacterInfo.PropertiesTemplateGroupIds.get_Item(0));
				_0024Oic();
			}
		}
	}

	private void _0024Oic()
	{
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
		_0024pic();
		if (EventOnPropertiesGroupDirty != null)
		{
			EventOnPropertiesGroupDirty(m_propertiesGroupIdMin);
		}
	}

	private void _0024pic()
	{
		_0024wBb();
		_0024UBb(new CommonPropertyInfo
		{
			Id = PropertiesId.PropertiesId_Level,
			Value = _0024ppb
		});
		_0024Ppb.PropertiesList.ForEach((CommonPropertyInfo p1) =>
		{
			_0024UBb(new CommonPropertyInfo
			{
				Id = p1.Id,
				Value = p1.Value
			});
		});
		_0024uBb();
	}
}
