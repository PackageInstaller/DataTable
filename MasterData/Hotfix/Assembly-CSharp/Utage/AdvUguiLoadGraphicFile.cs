using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/AdvUguiLoadGraphicFile")]
[ExecuteInEditMode]
public class AdvUguiLoadGraphicFile : MonoBehaviour
{
	public enum SizeSetting
	{
		RectSize,
		TextureSize,
		GraphicSize
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public AdvGraphicInfo graphic;

		public AdvUguiLoadGraphicFile _003C_003E4__this;

		public _003C_003Ec__DisplayClass21_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CLoadFile_003Eb__0()
		{
			string fileType = graphic.FileType;
			if (!(fileType == "2D") && (fileType == null || fileType.Length != 0))
			{
				if (fileType == "Dicing")
				{
					DicingImage dicingImage = _003C_003E4__this.ChangeGraphicComponent<DicingImage>();
					dicingImage.DicingData = graphic.File.UnityObject as DicingTextures;
					string subFileName = graphic.SubFileName;
					dicingImage.ChangePattern(subFileName);
					_003C_003E4__this.InitSize(new Vector2(dicingImage.PatternData.Width, dicingImage.PatternData.Height));
				}
				else
				{
					UnityEngine.Debug.LogError(graphic.FileType + " is not support ");
				}
			}
			else
			{
				RawImage rawImage = _003C_003E4__this.ChangeGraphicComponent<RawImage>();
				rawImage.texture = graphic.File.Texture;
				_003C_003E4__this.InitSize(new Vector2(rawImage.texture.width, rawImage.texture.height));
			}
			_003C_003E4__this.OnLoadEnd.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoWaitTextureFileLoading_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvUguiLoadGraphicFile _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ < (double)(/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ < (double)(/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoWaitTextureFileLoading_003Ed__23(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			AdvUguiLoadGraphicFile advUguiLoadGraphicFile = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!advUguiLoadGraphicFile.File.IsLoadEnd)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (advUguiLoadGraphicFile.File.Texture != null)
			{
				RawImage rawImage = advUguiLoadGraphicFile.ChangeGraphicComponent<RawImage>();
				rawImage.texture = advUguiLoadGraphicFile.File.Texture;
				advUguiLoadGraphicFile.InitSize(new Vector2(rawImage.texture.width, rawImage.texture.height));
			}
			advUguiLoadGraphicFile.OnLoadEnd.Invoke();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private AdvGraphicLoader loader;

	[SerializeField]
	private SizeSetting sizeSetting;

	public UnityEvent OnLoadEnd;

	public AdvGraphicLoader Loader => LHNGKALMHLN.EDMFCKNEDOJ(this, ref loader);

	protected virtual Graphic GraphicComponent { get; set; }

	protected virtual AssetFile File { get; set; }

	protected virtual AdvGraphicInfo GraphicInfo { get; set; }

	public SizeSetting RectSizeSetting
	{
		get
		{
			return sizeSetting;
		}
		set
		{
			sizeSetting = value;
		}
	}

	public virtual void LoadFile(AdvGraphicInfo graphic)
	{
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals14 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals14.graphic = graphic;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		GraphicInfo = CS_0024_003C_003E8__locals14.graphic;
		Loader.LoadGraphic(CS_0024_003C_003E8__locals14.graphic, () =>
		{
			string fileType = CS_0024_003C_003E8__locals14.graphic.FileType;
			if (!(fileType == "2D") && (fileType == null || fileType.Length != 0))
			{
				if (fileType == "Dicing")
				{
					DicingImage dicingImage = CS_0024_003C_003E8__locals14._003C_003E4__this.ChangeGraphicComponent<DicingImage>();
					dicingImage.DicingData = CS_0024_003C_003E8__locals14.graphic.File.UnityObject as DicingTextures;
					string subFileName = CS_0024_003C_003E8__locals14.graphic.SubFileName;
					dicingImage.ChangePattern(subFileName);
					CS_0024_003C_003E8__locals14._003C_003E4__this.InitSize(new Vector2(dicingImage.PatternData.Width, dicingImage.PatternData.Height));
				}
				else
				{
					UnityEngine.Debug.LogError(CS_0024_003C_003E8__locals14.graphic.FileType + " is not support ");
				}
			}
			else
			{
				RawImage rawImage = CS_0024_003C_003E8__locals14._003C_003E4__this.ChangeGraphicComponent<RawImage>();
				rawImage.texture = CS_0024_003C_003E8__locals14.graphic.File.Texture;
				CS_0024_003C_003E8__locals14._003C_003E4__this.InitSize(new Vector2(rawImage.texture.width, rawImage.texture.height));
			}
			CS_0024_003C_003E8__locals14._003C_003E4__this.OnLoadEnd.Invoke();
		});
	}

	public virtual void LoadTextureFile(string path)
	{
		ClearFile();
		File = AssetFileManager.Load(path, this);
		File.AddReferenceComponent(gameObject);
		File.Unuse(this);
		StartCoroutine(CoWaitTextureFileLoading());
	}

	[IteratorStateMachine(typeof(_003CCoWaitTextureFileLoading_003Ed__23))]
	protected virtual IEnumerator CoWaitTextureFileLoading()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoWaitTextureFileLoading_003Ed__23(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual T ChangeGraphicComponent<T>() where T : Graphic
	{
		if (GraphicComponent == null)
		{
			GraphicComponent = GetComponent<Graphic>();
		}
		if (GraphicComponent != null)
		{
			if (GraphicComponent is T)
			{
				return GraphicComponent as T;
			}
			UnityEngine.Object.DestroyImmediate(GraphicComponent);
		}
		GraphicComponent = gameObject.AddComponent<T>();
		return GraphicComponent as T;
	}

	protected virtual void InitSize(Vector2 resouceSize)
	{
		switch (RectSizeSetting)
		{
		case SizeSetting.TextureSize:
			LHNGKALMHLN.FHOHKHLGAMM(GraphicComponent.transform as RectTransform, resouceSize.x, resouceSize.y);
			break;
		case SizeSetting.GraphicSize:
		{
			if (GraphicInfo == null)
			{
				UnityEngine.Debug.LogError("graphic is null");
				break;
			}
			float fGCMPAFPBJP = resouceSize.x * GraphicInfo.Scale.x;
			float kLCPEBDGJAM = resouceSize.y * GraphicInfo.Scale.y;
			LHNGKALMHLN.FHOHKHLGAMM(GraphicComponent.transform as RectTransform, fGCMPAFPBJP, kLCPEBDGJAM);
			break;
		}
		case SizeSetting.RectSize:
			break;
		}
	}

	public virtual void ClearFile()
	{
		LHNGKALMHLN.OPLINAHOOBD(GraphicComponent);
		GraphicComponent = null;
		LHNGKALMHLN.BBLFBNKGGFJ<AssetFileReference>(gameObject);
		File = null;
		Loader.Unload();
		GraphicInfo = null;
	}

	public AdvUguiLoadGraphicFile()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
