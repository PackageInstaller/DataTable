using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class PlotImageTextPanelController : AnyInputGetPanelController
{
	private MonoPlotImageTextPanelController monoData;

	private Dictionary<ECompShowPos, PlotImageShowPosController> PlotImageShowPosControllers = new Dictionary<ECompShowPos, PlotImageShowPosController>();

	private float PlotImageTextHoldTime;

	protected override void OnOpen()
	{
		base.OnOpen();
		PlotImageShowPosController[] componentsInChildren = GetComponentsInChildren<PlotImageShowPosController>();
		if (componentsInChildren == null)
		{
			return;
		}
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
				PlotImageTextHoldTime = data.Time;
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
		string assetPath = string.Empty;
		if (tables.TbRoleAvatar.Get(data.Icon) != null && tables.TBIcon.Get(tables.TbRoleAvatar.Get(data.Icon).RoleCard) != null)
		{
			assetPath = tables.TBIcon.Get(tables.TbRoleAvatar.Get(data.Icon).RoleCard).SpritePath;
		}
		if (tables.TbRoleBase.Get(data.Sender) != null)
		{
			int? num = tables.TbRoleBase.Get(data.Sender).Name;
			if (num.HasValue)
			{
				posController.CharacterName.SetText((ulong)num.Value);
			}
		}
		posController.CharacterPortrait.sprite = AssetFacade4Battle.LoadSprite(assetPath);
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

	protected override void OnUpdate()
	{
		if (PlotImageTextHoldTime > 0f)
		{
			PlotImageTextHoldTime -= Time.deltaTime;
		}
		if (PlotImageTextHoldTime < 0f)
		{
			RemoveUpdate();
			DoAction();
		}
		else
		{
			base.OnUpdate();
		}
	}

	protected override void DoAction()
	{
		base.DoAction();
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PlotImageTextPanelController");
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
			monoData = GetComponent<MonoPlotImageTextPanelController>();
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
