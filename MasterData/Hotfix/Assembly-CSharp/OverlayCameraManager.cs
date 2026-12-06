using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OverlayCameraManager : IDisposable
{
	private List<Camera> _listNaniCamera = new List<Camera>();

	public List<Camera> ListNaniCamera => _listNaniCamera;

	public void AddOverlayCamera(OverlayCamera overlayCamera)
	{
		if (overlayCamera == null || overlayCamera.Camera == null)
		{
			return;
		}
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera == null)
		{
			return;
		}
		List<Camera> cameraStack = uICamera.GetUniversalAdditionalCameraData().cameraStack;
		if (cameraStack.Contains(overlayCamera.Camera))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < cameraStack.Count; i++)
		{
			if (cameraStack.get_Item(i).gameObject.GetComponent<OverlayCamera>().type > overlayCamera.type)
			{
				cameraStack.Insert(i, overlayCamera.Camera);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			cameraStack.Add(overlayCamera.Camera);
		}
	}

	public void RemoveOverlayCamera(OverlayCamera overlayCamera)
	{
		if (overlayCamera == null || overlayCamera.Camera == null || !MonoSingleton<RenderMgr>.Valid())
		{
			return;
		}
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (!(uICamera == null))
		{
			List<Camera> cameraStack = uICamera.GetUniversalAdditionalCameraData().cameraStack;
			if (cameraStack.Contains(overlayCamera.Camera))
			{
				cameraStack.Remove(overlayCamera.Camera);
			}
		}
	}

	public void AddNaniCamera(Camera camera)
	{
		if (!(camera == null) && !_listNaniCamera.Contains(camera))
		{
			_listNaniCamera.Add(camera);
		}
	}

	public void RemoveNaniCamera(Camera camera)
	{
		if (!(camera == null) && _listNaniCamera.Contains(camera))
		{
			_listNaniCamera.Remove(camera);
		}
	}

	public void SwitchCamera(CameraMode mode)
	{
		switch (mode)
		{
		case CameraMode.Common:
		{
			if (MonoSingleton<GUIRoot>.Valid())
			{
				Camera uICamera2 = MonoSingleton<GUIRoot>.Get().UICamera;
				if (uICamera2 != null)
				{
					uICamera2.enabled = true;
				}
			}
			for (int j = 0; j < ListNaniCamera.Count; j++)
			{
				ListNaniCamera.get_Item(j).enabled = false;
			}
			break;
		}
		case CameraMode.Nani:
		{
			if (MonoSingleton<GUIRoot>.Valid())
			{
				Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
				if (uICamera != null)
				{
					uICamera.enabled = false;
				}
			}
			for (int i = 0; i < ListNaniCamera.Count; i++)
			{
				GLMisc.SetActive(ListNaniCamera.get_Item(i).gameObject, in_enable: true);
				ListNaniCamera.get_Item(i).enabled = true;
			}
			break;
		}
		}
	}

	public void Dispose()
	{
	}
}
