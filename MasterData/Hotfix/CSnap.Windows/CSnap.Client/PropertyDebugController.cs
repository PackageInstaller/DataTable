#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PropertyDebugController : APanelController
{
	public UITextMeshPro textProperty;

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate(4);
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
	}

	protected override void OnUpdate()
	{
		Input.GetKey(KeyCode.Escape);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		PropertyDebugComponent singletonComponent = world.GetSingletonComponent<PropertyDebugComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		uint debugEntityId = singletonComponent.debugEntityId;
		Entity entity = world.GetEntity(debugEntityId);
		if (entity == null)
		{
			return;
		}
		try
		{
			Dictionary<EPropertyEnum, float> propertyDictionary = entity.GetComponent<PropertyComponent, Game>().PropertyDictionary;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine($"Entity:{debugEntityId}");
			foreach (KeyValuePair<EPropertyEnum, float> item in propertyDictionary)
			{
				EPropertyEnum key = item.Key;
				_ = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPropertyClamp;
				stringBuilder.AppendLine($"{item.Key}:{GamePlayStaticUtils.GetFinalPropertyValue(world, debugEntityId, key)}");
			}
			textProperty.text = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			Log.Error(ex.ToString());
		}
	}
}
