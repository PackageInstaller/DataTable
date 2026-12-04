using CSnap.Core;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Client;

public class HUDGroupInteractItemView : HUDGroupItemView
{
	private InteractInstance m_cacheTbData;

	public InteractInstance cacheTbData
	{
		get
		{
			if (m_cacheTbData == null)
			{
				InteractNetDataComponent component = OwnerEntity.GetComponent<InteractNetDataComponent>();
				if (component != null)
				{
					m_cacheTbData = PbConfigManager.GetTables().TbInteractInstance.Get(component.InstanceId);
				}
			}
			return m_cacheTbData;
		}
	}

	protected override float GetHeight()
	{
		if (cacheTbData == null || cacheTbData.HudPosition == null || cacheTbData.HudPosition.Count < 2)
		{
			return 0f;
		}
		if (CharacterControllerProxy != null)
		{
			return CharacterControllerProxy.GetPosition().ToVector3().y + cacheTbData.HudPosition.get_Item(1);
		}
		return cacheTbData.HudPosition.get_Item(1);
	}

	protected override float GetUIHeight()
	{
		if (cacheTbData == null || cacheTbData.HudPosition == null || cacheTbData.HudPosition.Count < 2)
		{
			return 0f;
		}
		if (CharacterControllerProxy != null)
		{
			return CharacterControllerProxy.GetPosition().ToVector3().y + cacheTbData.HudPosition.get_Item(1);
		}
		return cacheTbData.HudPosition.get_Item(1);
	}

	protected override float GetRadius()
	{
		return 0.5f;
	}
}
