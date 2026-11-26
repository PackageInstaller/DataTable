using System;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public abstract class FluentAction<T> : BaseDebugAction where T : FluentAction<T>
{
	public T WithCategory(string category)
	{
		Category = category;
		return (T)this;
	}

	public T WithGroup(string group)
	{
		Group = group;
		return (T)this;
	}

	public T WithDisplayName(string displayName)
	{
		DisplayName = displayName;
		return (T)this;
	}

	public T WithSaveKey(string saveKey)
	{
		SaveKey = saveKey;
		return (T)this;
	}

	public T WithShortCut(KeyCode keyCode)
	{
		ShortCut = keyCode;
		return (T)this;
	}

	public T WithSubShortCut(KeyCode keyCode)
	{
		SubShortCut = keyCode;
		return (T)this;
	}

	public T WithExtraPanel(IPanelProvider panelProvider)
	{
		extraPanelProvider = panelProvider;
		return (T)this;
	}

	public T WithOnActiveChanged(Action<bool> onActiveChanged)
	{
		OnActiveChanged = onActiveChanged;
		return (T)this;
	}

	public T WithOnActiveUpdate(Action<float> onActiveUpdate)
	{
		OnActiveUpdate = onActiveUpdate;
		return (T)this;
	}
}
