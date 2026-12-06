using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering;

public class NaniCamera : MonoBehaviour
{
	[Header("NaniUI相机后效")]
	public Volume UivVolume;

	private Dictionary<string, bool> _saveVolumes = new Dictionary<string, bool>();

	private void Awake()
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			Camera component = GetComponent<Camera>();
			if (component != null)
			{
				Singleton<OverlayCameraManager>.Get().AddNaniCamera(component);
				GLMisc.SetActive(component.gameObject, in_enable: false);
			}
		}
		Singleton<SignalManager>.Get().Subscribe<Signal_Volume_NaniUI_SetOldMovie>(CallBack_SetOldMovie);
		Singleton<SignalManager>.Get().Subscribe<Signal_Volume_NaniUI_EnablePP>(CallBack_EnablePP);
	}

	private void OnDestroy()
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			Camera component = GetComponent<Camera>();
			if (component != null)
			{
				Singleton<OverlayCameraManager>.Get().RemoveNaniCamera(component);
			}
		}
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Volume_NaniUI_SetOldMovie>(CallBack_SetOldMovie);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Volume_NaniUI_EnablePP>(CallBack_EnablePP);
	}

	private void CallBack_EnablePP(bool enable)
	{
		if (UivVolume == null || UivVolume.profile == null)
		{
			return;
		}
		if (!enable)
		{
			_saveVolumes.Clear();
			List<VolumeComponent> components = UivVolume.profile.components;
			if (components != null && components.Count != 0)
			{
				for (int i = 0; i < components.Count; i++)
				{
					_saveVolumes.Add(components.get_Item(i).name, components.get_Item(i).active);
					components.get_Item(i).active = false;
				}
			}
			return;
		}
		List<VolumeComponent> components2 = UivVolume.profile.components;
		if (components2 != null && components2.Count != 0)
		{
			for (int j = 0; j < components2.Count; j++)
			{
				_saveVolumes.TryGetValue(components2.get_Item(j).name, out var value);
				components2.get_Item(j).active = value;
			}
		}
	}

	public void SetOldMovie(bool isOpen)
	{
		CallBack_SetOldMovie(isOpen);
	}

	private void CallBack_SetOldMovie(bool isOpen)
	{
		if (UivVolume == null || UivVolume.profile == null)
		{
			return;
		}
		List<VolumeComponent> components = UivVolume.profile.components;
		if (components == null || components.Count == 0)
		{
			return;
		}
		for (int i = 0; i < components.Count; i++)
		{
			if (components.get_Item(i) is RFVolOldMovie)
			{
				((RFVolOldMovie)components.get_Item(i)).active = isOpen;
			}
		}
	}
}
