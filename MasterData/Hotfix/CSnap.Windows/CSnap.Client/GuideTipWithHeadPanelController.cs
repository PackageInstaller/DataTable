#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class GuideTipWithHeadPanelController : AnyInputGetPanelController
{
	private MonoGuideTipWithHeadPanelController monoData;

	private Dictionary<ECompShowPos, PlotImageShowPosController> PlotImageShowPosControllers = new Dictionary<ECompShowPos, PlotImageShowPosController>();

	protected override void OnOpen()
	{
		base.OnOpen();
		PlotImageShowPosController[] componentsInChildren = GetComponentsInChildren<PlotImageShowPosController>(includeInactive: true);
		if (componentsInChildren != null)
		{
			PlotImageShowPosController[] array = componentsInChildren;
			foreach (PlotImageShowPosController plotImageShowPosController in array)
			{
				if (!PlotImageShowPosControllers.ContainsKey(plotImageShowPosController.CompShowPos))
				{
					PlotImageShowPosControllers.Add(plotImageShowPosController.CompShowPos, plotImageShowPosController);
					plotImageShowPosController.gameObject.SetActive(value: false);
				}
			}
		}
		GuideTipPanelParameterData guideTipPanelParameterData = (GuideTipPanelParameterData)Data;
		InforFull(guideTipPanelParameterData.data);
		if (guideTipPanelParameterData.parentTrans != null)
		{
			transform.SetParent(guideTipPanelParameterData.parentTrans);
			transform.localPosition = guideTipPanelParameterData.data.DialoguePos;
		}
		else
		{
			Log.Error("GuideTipPanelController parentData isNull!!");
		}
	}

	private void InforFull(dialogueConfig data)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			Tables tables = world.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables();
			SetDataByTable(tables, data);
		}
		else
		{
			SetDataByTable(PbConfigManager.GetTables(), data);
		}
	}

	private void InforFull(dialogueConfig data, Transform _transform)
	{
		if (transform != null)
		{
			transform.SetParent(_transform);
			transform.localPosition = data.DialoguePos;
		}
		InforFull(data);
	}

	private void SetDataByTable(Tables tables, dialogueConfig data)
	{
		if (tables != null && data != null)
		{
			PlotImageShowPosController plotImageShowPosController = null;
			plotImageShowPosController = GetPosController(data);
			if (plotImageShowPosController != null)
			{
				plotImageShowPosController.gameObject.SetActive(value: true);
				FullCharacter(plotImageShowPosController, data, tables);
				FullDialogue(plotImageShowPosController, data, tables);
				Signals.Get<DynamicPosSetSignal>().Dispatch(data.DialoguePlace, ScreenId);
			}
		}
	}

	private PlotImageShowPosController GetPosController(dialogueConfig data)
	{
		switch (data.IconPlace)
		{
		case 1:
			if (PlotImageShowPosControllers.ContainsKey(ECompShowPos.Left))
			{
				return PlotImageShowPosControllers.get_Item(ECompShowPos.Left);
			}
			break;
		case 2:
			if (PlotImageShowPosControllers.ContainsKey(ECompShowPos.Right))
			{
				return PlotImageShowPosControllers.get_Item(ECompShowPos.Right);
			}
			break;
		default:
			CSnapLogInstance.Error($"[GuideTipWithHeadPanelController] iconPlace error. id:{data.Id} iconPlace:{data.IconPlace}");
			break;
		}
		return null;
	}

	private void FullDialogue(PlotImageShowPosController posController, dialogueConfig data, Tables tables)
	{
		if (data.Content.HasValue)
		{
			posController.Content.SetText((ulong)data.Content.Value);
		}
	}

	private void FullCharacter(PlotImageShowPosController posController, dialogueConfig data, Tables tables)
	{
		string text = tables.TBIcon.Get(data.Icon)?.SpritePath;
		posController.CharacterName.text = "";
		if (LocalizationManager.Instance.TryGetLanguage((ulong)data.Sender, out var value))
		{
			posController.CharacterName.text = value;
		}
		if (tables.TbRoleBase.Get(data.Sender) != null)
		{
			int? num = tables.TbRoleBase.Get(data.Sender).Name;
			if (num.HasValue)
			{
				posController.CharacterName.SetText((ulong)num.Value);
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			posController.CharacterPortrait.sprite = AssetFacadeAdapter.LoadSprite(text);
		}
		else
		{
			Log.Error($"[GuideTipWithHeadPanel] Load Character Head Image Fail!!! Check dialogue.xlsx {data.Id},{data.Group}.Icon {data.Icon}");
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		ClearData();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void ClearData()
	{
		foreach (PlotImageShowPosController value in PlotImageShowPosControllers.Values)
		{
			value.gameObject.SetActive(value: false);
		}
		PlotImageShowPosControllers.Clear();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideTipWithHeadPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<DialogueInforFull>().AddListener(InforFull);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<DialogueInforFull>().RemoveListener(InforFull);
	}
}
