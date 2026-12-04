#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using UnityEngine;

namespace CSnap.UIFramework;

public class PanelUILayer : AUILayer<IPanelController>
{
	[SerializeField]
	[Tooltip("Settings for the priority para-layers. A Panel registered to this layer will be reparented to a different para-layer object depending on its Priority.")]
	private PanelPriorityLayerList priorityLayers;

	private Dictionary<string, IPanelController> panelDic;

	private Dictionary<string, IPanelController> popPanelDic;

	private Dictionary<string, IPanelController> compulsionPanelDic;

	private Dictionary<string, IPanelController> tipsPanelDic;

	private Dictionary<string, IPanelController> tutorialPanelDic;

	private Dictionary<string, IPanelController> systemPanelDic;

	private List<IPanelController> _screensToRemove = new List<IPanelController>(30);

	public override void Initialize()
	{
		base.Initialize();
		panelDic = new Dictionary<string, IPanelController>();
		popPanelDic = new Dictionary<string, IPanelController>();
		compulsionPanelDic = new Dictionary<string, IPanelController>();
		tipsPanelDic = new Dictionary<string, IPanelController>();
		tutorialPanelDic = new Dictionary<string, IPanelController>();
		systemPanelDic = new Dictionary<string, IPanelController>();
	}

	public override void ReparentScreen(IUIScreenController controller, Transform screenTransform)
	{
		if (controller is IPanelController panelController)
		{
			ReparentToParaLayer(panelController.Priority, screenTransform);
		}
		else
		{
			base.ReparentScreen(controller, screenTransform);
		}
	}

	public override void OpenScreen(IPanelController screen, string parentIds = null, bool isImmediate = false)
	{
		parentIds = GetParentIds(parentIds, screen.InGameUILayer);
		if (string.IsNullOrEmpty(parentIds))
		{
			AddToDic(screen);
		}
		else
		{
			screen.SetParentUI(parentIds);
		}
		screen.Open(playAnim: true);
	}

	public override void OpenScreen<TProps>(IPanelController screen, TProps properties, string parentIds = null, bool isImmediate = false)
	{
		parentIds = GetParentIds(parentIds, screen.InGameUILayer);
		if (string.IsNullOrEmpty(parentIds))
		{
			AddToDic(screen);
		}
		else
		{
			screen.SetParentUI(parentIds);
		}
		screen.Open(playAnim: true, properties);
	}

	public override void CloseScreen(IPanelController screen)
	{
		if (screen.IsVisible)
		{
			RemoveFromDic(screen);
			base.CloseScreen(screen);
			screen.Close(animate: true);
		}
	}

	public bool IsPanelVisible(string panelId, out bool isFadeIn, out bool isFadeOut, out IPanelController ctl)
	{
		if (registeredScreens != null && registeredScreens.TryGetValue(panelId, out var value))
		{
			isFadeIn = value.IsFadeIn;
			isFadeOut = value.IsFadeOut;
			ctl = value;
			return value.IsVisible;
		}
		isFadeIn = false;
		isFadeOut = false;
		ctl = null;
		return false;
	}

	public bool IsPanelVisible(string panelId)
	{
		if (registeredScreens != null && registeredScreens.TryGetValue(panelId, out var value))
		{
			return value.IsVisible;
		}
		return false;
	}

	public bool IsPanelShow(string panelId)
	{
		if (registeredScreens != null && registeredScreens.TryGetValue(panelId, out var value))
		{
			if (!value.IsFadeing)
			{
				return value.IsShow;
			}
			return false;
		}
		return false;
	}

	public bool IsPanelHide(string panelId)
	{
		if (registeredScreens != null && registeredScreens.TryGetValue(panelId, out var value))
		{
			return !value.IsShow;
		}
		return false;
	}

	private void ReparentToParaLayer(PanelPriority priority, Transform screenTransform)
	{
		if (!priorityLayers.ParaLayerLookup.TryGetValue(priority, out var value))
		{
			value = transform;
		}
		screenTransform.SetParent(value, worldPositionStays: false);
	}

	private void AddToDic(IPanelController screen)
	{
		switch (screen.Priority)
		{
		case PanelPriority.None:
			if (!panelDic.ContainsKey(screen.ScreenId))
			{
				panelDic.Add(screen.ScreenId, screen);
			}
			break;
		case PanelPriority.Prioritary:
			if (!popPanelDic.ContainsKey(screen.ScreenId))
			{
				popPanelDic.Add(screen.ScreenId, screen);
			}
			break;
		case PanelPriority.Compulsion:
			if (!compulsionPanelDic.ContainsKey(screen.ScreenId))
			{
				compulsionPanelDic.Add(screen.ScreenId, screen);
			}
			break;
		case PanelPriority.Tips:
			if (!tipsPanelDic.ContainsKey(screen.ScreenId))
			{
				tipsPanelDic.Add(screen.ScreenId, screen);
			}
			break;
		case PanelPriority.Tutorial:
			if (!tutorialPanelDic.ContainsKey(screen.ScreenId))
			{
				tutorialPanelDic.Add(screen.ScreenId, screen);
			}
			break;
		case PanelPriority.System:
			if (!systemPanelDic.ContainsKey(screen.ScreenId))
			{
				systemPanelDic.Add(screen.ScreenId, screen);
			}
			break;
		}
	}

	public override void ClearAllCache()
	{
		_screensToRemove.Clear();
		foreach (KeyValuePair<string, IPanelController> registeredScreen in registeredScreens)
		{
			if (!registeredScreen.Value.IsVisible)
			{
				_screensToRemove.Add(registeredScreen.Value);
				RemoveFromDic(registeredScreen.Value);
			}
		}
		foreach (IPanelController item in _screensToRemove)
		{
			item.Clear();
		}
		CleanupInvalidPanels();
	}

	private void RemoveFromDic(IPanelController screen)
	{
		switch (screen.Priority)
		{
		case PanelPriority.None:
			if (panelDic.ContainsKey(screen.ScreenId))
			{
				panelDic.Remove(screen.ScreenId);
			}
			break;
		case PanelPriority.Prioritary:
			if (popPanelDic.ContainsKey(screen.ScreenId))
			{
				popPanelDic.Remove(screen.ScreenId);
			}
			break;
		case PanelPriority.Compulsion:
			if (compulsionPanelDic.ContainsKey(screen.ScreenId))
			{
				compulsionPanelDic.Remove(screen.ScreenId);
			}
			break;
		case PanelPriority.Tips:
			if (tipsPanelDic.ContainsKey(screen.ScreenId))
			{
				tipsPanelDic.Remove(screen.ScreenId);
			}
			break;
		case PanelPriority.Tutorial:
			if (tutorialPanelDic.ContainsKey(screen.ScreenId))
			{
				tutorialPanelDic.Remove(screen.ScreenId);
			}
			break;
		case PanelPriority.System:
			if (systemPanelDic.ContainsKey(screen.ScreenId))
			{
				systemPanelDic.Remove(screen.ScreenId);
			}
			break;
		}
	}

	public void CleanupInvalidPanels()
	{
		CleanupDictionary(panelDic);
		CleanupDictionary(popPanelDic);
		CleanupDictionary(compulsionPanelDic);
		CleanupDictionary(tipsPanelDic);
		CleanupDictionary(tutorialPanelDic);
		CleanupDictionary(systemPanelDic);
	}

	private void CleanupDictionary(Dictionary<string, IPanelController> dic)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, IPanelController> item in dic)
		{
			if (item.Value == null || item.Value.IsDestroyed)
			{
				list.Add(item.Key);
				CSnapLogInstance.Publish("[PanelUILayer] Remove Invalid Panel{0}!!", item.Key);
			}
		}
		foreach (string item2 in list)
		{
			dic.Remove(item2);
		}
	}

	public int GetPanelCount(UILayer layer)
	{
		return layer switch
		{
			UILayer.Panel => panelDic.Count, 
			UILayer.PopPanel => popPanelDic.Count, 
			UILayer.CompulsionPanel => compulsionPanelDic.Count, 
			UILayer.TipsPanel => tipsPanelDic.Count, 
			UILayer.TutorialPanel => tutorialPanelDic.Count, 
			UILayer.SystemPanel => systemPanelDic.Count, 
			_ => 0, 
		};
	}

	public void ResetPanelLayerOrder(UILayer uilayer)
	{
		Dictionary<string, IPanelController> dictionary = GetPanelDicByOrder(uilayer);
		int count = dictionary.Count;
		if (count <= 0)
		{
			return;
		}
		if (count >= 10)
		{
			CSnapLogInstance.Error($"[UILayer] {uilayer} Layer Screens more than 10!!!!!");
			return;
		}
		IPanelController[] array = new IPanelController[count];
		int num = 0;
		foreach (IPanelController value in dictionary.Values)
		{
			array[num++] = value;
		}
		Array.Sort(array, (IPanelController a, IPanelController b) => a.SortingOrder.CompareTo(b.SortingOrder));
		for (int num2 = 0; num2 < count; num2++)
		{
			array[num2].SortingOrder = uiFrame.GetOrderByLayer(uilayer);
		}
		Dictionary<string, IPanelController> GetPanelDicByOrder(UILayer uILayer)
		{
			return uILayer switch
			{
				UILayer.Panel => panelDic, 
				UILayer.PopPanel => popPanelDic, 
				UILayer.CompulsionPanel => compulsionPanelDic, 
				UILayer.TipsPanel => tipsPanelDic, 
				UILayer.TutorialPanel => tutorialPanelDic, 
				UILayer.SystemPanel => systemPanelDic, 
				_ => throw new ArgumentException($"[UILayer] Can not Get {uILayer} Layer Screens In PanelLayer!!!!!!"), 
			};
		}
	}

	public override void CloseAll(string[] exceptions = null, bool shouldAnimateWhenHiding = false)
	{
		foreach (KeyValuePair<string, IPanelController> registeredScreen in registeredScreens)
		{
			if (registeredScreen.Value.IsVisible && (exceptions == null || !exceptions.Contains(registeredScreen.Key)))
			{
				RemoveFromDic(registeredScreen.Value);
				base.CloseScreen(registeredScreen.Value);
				registeredScreen.Value.Close(shouldAnimateWhenHiding);
			}
		}
	}

	public void ClosePanelByLayer(PanelPriority layer, bool animate = false)
	{
		Dictionary<string, IPanelController> panelsByLayer = GetPanelsByLayer(layer);
		foreach (IPanelController value in panelsByLayer.Values)
		{
			if (value.IsVisible)
			{
				base.CloseScreen(value);
				value.Close(animate);
			}
		}
		panelsByLayer.Clear();
	}

	public void HidePanelByLayer(PanelPriority layer)
	{
		foreach (IPanelController value in GetPanelsByLayer(layer).Values)
		{
			if (value.IsShow)
			{
				value.Hide();
			}
		}
	}

	public void ShowPanelByLayer(PanelPriority layer)
	{
		foreach (IPanelController value in GetPanelsByLayer(layer).Values)
		{
			if (!value.IsShow)
			{
				value.Show();
			}
		}
	}

	public void ClearDic()
	{
		panelDic.Clear();
		popPanelDic.Clear();
		compulsionPanelDic.Clear();
		tipsPanelDic.Clear();
		tutorialPanelDic.Clear();
		systemPanelDic.Clear();
	}

	public IPanelController GetPanelEntityByScreenId(string screenId)
	{
		if (panelDic.ContainsKey(screenId))
		{
			return panelDic.get_Item(screenId);
		}
		if (popPanelDic.ContainsKey(screenId))
		{
			return popPanelDic.get_Item(screenId);
		}
		if (compulsionPanelDic.ContainsKey(screenId))
		{
			return compulsionPanelDic.get_Item(screenId);
		}
		if (tipsPanelDic.ContainsKey(screenId))
		{
			return tipsPanelDic.get_Item(screenId);
		}
		if (tutorialPanelDic.ContainsKey(screenId))
		{
			return tutorialPanelDic.get_Item(screenId);
		}
		if (systemPanelDic.ContainsKey(screenId))
		{
			return systemPanelDic.get_Item(screenId);
		}
		return null;
	}

	private Dictionary<string, IPanelController> GetPanelsByLayer(PanelPriority layer)
	{
		return layer switch
		{
			PanelPriority.Prioritary => popPanelDic, 
			PanelPriority.Compulsion => compulsionPanelDic, 
			PanelPriority.Tips => tipsPanelDic, 
			PanelPriority.Tutorial => tutorialPanelDic, 
			PanelPriority.System => systemPanelDic, 
			_ => panelDic, 
		};
	}
}
