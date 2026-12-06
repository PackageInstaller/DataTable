using System;
using UnityEngine;

namespace GameLogic.UI;

[ExecuteAlways]
public class UIController : MonoBehaviour
{
	[Serializable]
	public class Controller
	{
		public int Index;

		public string Name;

		public UIWidgetData[] UIWidgetDatas;

		public UILabelData[] UILabelDatas;

		public UI2DSpriteData[] UI2DSpriteDatas;

		public UITextureData[] UITextureDatas;

		public void OnSwitch()
		{
			UILabelData[] uILabelDatas = UILabelDatas;
			for (int i = 0; i < uILabelDatas.Length; i++)
			{
				uILabelDatas[i].OnSwitch();
			}
			UI2DSpriteData[] uI2DSpriteDatas = UI2DSpriteDatas;
			for (int i = 0; i < uI2DSpriteDatas.Length; i++)
			{
				uI2DSpriteDatas[i].OnSwitch();
			}
			UITextureData[] uITextureDatas = UITextureDatas;
			for (int i = 0; i < uITextureDatas.Length; i++)
			{
				uITextureDatas[i].OnSwitch();
			}
			UIWidgetData[] uIWidgetDatas = UIWidgetDatas;
			for (int i = 0; i < uIWidgetDatas.Length; i++)
			{
				uIWidgetDatas[i].OnSwitch();
			}
		}
	}

	[Serializable]
	public class ControllBaseData
	{
		public MonoBehaviour _mono;

		public bool active;

		public Vector3 localPosition;

		public Quaternion localRotation;

		public Vector3 localScale;

		public virtual void Update(MonoBehaviour mono)
		{
			_mono = mono;
			active = mono.gameObject.activeSelf;
			localPosition = mono.transform.localPosition;
			localRotation = mono.transform.localRotation;
			localScale = mono.transform.localScale;
		}

		public virtual void OnSwitch()
		{
			_mono.transform.gameObject.SetActive(active);
			_mono.transform.localPosition = localPosition;
			_mono.transform.localRotation = localRotation;
			_mono.transform.localScale = localScale;
		}
	}

	[Serializable]
	public class UIWidgetData : ControllBaseData
	{
		public float alpha;

		public int width;

		public int height;

		public override void Update(MonoBehaviour mono)
		{
			base.Update(mono);
			UIWidget uIWidget = (UIWidget)_mono;
			alpha = uIWidget.alpha;
			width = uIWidget.width;
			height = uIWidget.height;
		}

		public override void OnSwitch()
		{
			base.OnSwitch();
			UIWidget uIWidget = (UIWidget)_mono;
			uIWidget.alpha = alpha;
			uIWidget.width = width;
			uIWidget.height = height;
		}
	}

	[Serializable]
	public class UILabelData : UIWidgetData
	{
		public Color color;

		public int fontSize;

		public override void Update(MonoBehaviour mono)
		{
			base.Update(mono);
			UILabel uILabel = (UILabel)_mono;
			color = uILabel.color;
			fontSize = uILabel.fontSize;
		}

		public override void OnSwitch()
		{
			base.OnSwitch();
			UILabel uILabel = (UILabel)_mono;
			uILabel.color = color;
			uILabel.fontSize = fontSize;
		}
	}

	[Serializable]
	public class UI2DSpriteData : UIWidgetData
	{
		public Color color;

		public UIBasicSprite.Flip flip;

		public Shader shader;

		public override void Update(MonoBehaviour mono)
		{
			base.Update(mono);
			UI2DSprite uI2DSprite = (UI2DSprite)_mono;
			color = uI2DSprite.color;
			width = uI2DSprite.width;
			height = uI2DSprite.height;
			flip = uI2DSprite.flip;
			shader = uI2DSprite.shader;
		}

		public override void OnSwitch()
		{
			base.OnSwitch();
			UI2DSprite uI2DSprite = (UI2DSprite)_mono;
			uI2DSprite.color = color;
			uI2DSprite.width = width;
			uI2DSprite.height = height;
			uI2DSprite.flip = flip;
			uI2DSprite.shader = shader;
		}
	}

	[Serializable]
	public class UITextureData : UIWidgetData
	{
		public Color color;

		public UIBasicSprite.Flip flip;

		public Shader shader;

		public override void Update(MonoBehaviour mono)
		{
			base.Update(mono);
			UITexture uITexture = (UITexture)_mono;
			color = uITexture.color;
			width = uITexture.width;
			height = uITexture.height;
			flip = uITexture.flip;
			shader = uITexture.shader;
		}

		public override void OnSwitch()
		{
			base.OnSwitch();
			UITexture uITexture = (UITexture)_mono;
			uITexture.color = color;
			uITexture.width = width;
			uITexture.height = height;
			uITexture.flip = flip;
			uITexture.shader = shader;
		}
	}

	public int selectedIndex;

	public string selectedName;

	public Controller[] controllers;

	public void Switch(int index)
	{
		if (index < controllers.Length)
		{
			Controller controllerData = controllers[index];
			Switch(controllerData);
		}
	}

	public void Switch(string name)
	{
		Controller[] array = controllers;
		foreach (Controller controller in array)
		{
			if (controller.Name == name)
			{
				Switch(controller);
			}
		}
	}

	private void Switch(Controller controllerData)
	{
		selectedName = controllerData.Name;
		selectedIndex = controllerData.Index;
		controllerData.OnSwitch();
	}

	private void Update()
	{
	}
}
