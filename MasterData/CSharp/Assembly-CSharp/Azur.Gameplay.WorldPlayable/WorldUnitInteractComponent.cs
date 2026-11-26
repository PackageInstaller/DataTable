using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitInteractComponent : AzurUnitComponentBase
{
	internal override void OnInit()
	{
		if (m_Target is WorldUnit)
		{
			AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
			if (component != null)
			{
				component.InternalOnInstanceCreated -= OnInstanceCreated;
				component.InternalOnInstanceCreated += OnInstanceCreated;
				component.InternalOnInstanceDestroy -= OnInstanceDestroy;
				component.InternalOnInstanceDestroy += OnInstanceDestroy;
			}
		}
	}

	protected override void OnDispose()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
			component.InternalOnInstanceDestroy -= OnInstanceDestroy;
		}
		base.OnDispose();
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase obj)
	{
		PlayableObjectConfig playableObjectConfig = belongObject?.Cfg;
		if (playableObjectConfig == null || !(obj is WorldUnitInstanceComponent { entity: { } entity }))
		{
			return;
		}
		if (playableObjectConfig.blockDefaultInteract)
		{
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(entity.BindHandle);
		}
		PlayableInteractOverrideConfig interactOverrideConfig = playableObjectConfig.interactOverrideConfig;
		if (interactOverrideConfig?.additionalInteracts == null || interactOverrideConfig.additionalInteracts.Count == 0)
		{
			return;
		}
		EntityHandle bindHandle = entity.BindHandle;
		foreach (PlayableInteractOverrideEntry additionalInteract in interactOverrideConfig.additionalInteracts)
		{
			if (additionalInteract.interactId <= 0)
			{
				continue;
			}
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(bindHandle, additionalInteract.interactId, additionalInteract.interactParam ?? string.Empty);
			if (worldInteractObject == null)
			{
				continue;
			}
			WorldInteractData data = worldInteractObject.GetData();
			if (!string.IsNullOrEmpty(additionalInteract.btnName))
			{
				TDWords data2 = TDWordsTable.GetData(additionalInteract.btnName);
				if (data2 != null)
				{
					data.SetLangString(data2.words);
				}
				else
				{
					data.SetCustomBtnName(additionalInteract.btnName);
				}
			}
			if (!string.IsNullOrEmpty(additionalInteract.btnIcon))
			{
				data.OverrideBtnIcon = additionalInteract.btnIcon;
			}
			data.playAnimation = additionalInteract.playAnim;
			if ((float)additionalInteract.range > 0.01f)
			{
				worldInteractObject.UpdateCheckRange(additionalInteract.range);
			}
		}
	}

	private void OnInstanceDestroy(AzurUnitInstanceComponentBase obj)
	{
		if (obj is WorldUnitInstanceComponent { entity: { } entity })
		{
			AzurWorld.InteractMgr.RemoveMonoInteractComponent(entity.data.transform.gameObject);
		}
	}
}
