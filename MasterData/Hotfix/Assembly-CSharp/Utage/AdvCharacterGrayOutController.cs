using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Extra/AdvCharacterGrayOutController")]
public class AdvCharacterGrayOutController : MonoBehaviour
{
	[Flags]
	public enum LightingMask
	{
		Talking = 1,
		NewCharacerInPage = 2,
		NoChanageIfTextOnly = 4
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public AdvGraphicLayer layer;

		public _003C_003Ec__DisplayClass48_0()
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

		internal bool _003CIsLightingCharacter_003Eb__0(AdvGraphicLayer x)
		{
			if (x != null && x.DefaultObject != null)
			{
				return x.DefaultObject.name == layer.DefaultObject.name;
			}
			return false;
		}

		internal bool _003CIsLightingCharacter_003Eb__1(string x)
		{
			return x == layer.DefaultObject.name;
		}
	}

	[CompilerGenerated]
	private sealed class _003CFadeColor_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvCharacterGrayOutController _003C_003E4__this;

		public AdvEffectColor effect;

		public Color from;

		public Color to;

		private float _003Celapsed_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBC*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBC*/;
			}
		}

		[DebuggerHidden]
		public _003CFadeColor_003Ed__51(int _003C_003E1__state)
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
			AdvCharacterGrayOutController advCharacterGrayOutController = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				_003Celapsed_003E5__2 += advCharacterGrayOutController.Engine.Time.DeltaTime;
				if (_003Celapsed_003E5__2 >= advCharacterGrayOutController.fadeTime)
				{
					_003Celapsed_003E5__2 = advCharacterGrayOutController.fadeTime;
				}
				effect.CustomColor = Color.Lerp(from, to, _003Celapsed_003E5__2 / advCharacterGrayOutController.FadeTime);
				if (_003Celapsed_003E5__2 >= advCharacterGrayOutController.fadeTime)
				{
					return false;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				_003Celapsed_003E5__2 = 0f;
			}
			_003C_003E2__current = new WaitForEndOfFrame();
			_003C_003E1__state = 1;
			return true;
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

	[SerializeField]
	protected AdvEngine engine;

	[EnumFlags]
	[SerializeField]
	private LightingMask mask = LightingMask.Talking;

	private Color bgMainColor = Color.white;

	[SerializeField]
	private Color mainColor = Color.white;

	[SerializeField]
	private Color subColor = Color.gray;

	public Color commColor = new Color(0.61f, 0.78f, 0.91f, 1f);

	public Color disableCommColor = new Color(0.61f, 0.78f, 0.91f, 0.78f);

	[SerializeField]
	private float scale = 0.99f;

	[SerializeField]
	private float fadeTime = 0.2f;

	[SerializeField]
	private List<string> noGrayoutCharacters = new List<string>();

	private bool isChanged;

	private List<AdvGraphicLayer> pageBeginLayer;

	[SerializeField]
	private bool enableChangeOrder;

	[SerializeField]
	public int orderOffset = 100;

	private Dictionary<AdvGraphicLayer, int> defaultOrders = new Dictionary<AdvGraphicLayer, int>();

	private Dictionary<AdvGraphicLayer, bool> mLightDict = new Dictionary<AdvGraphicLayer, bool>();

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public LightingMask Mask
	{
		get
		{
			return mask;
		}
		set
		{
			mask = value;
		}
	}

	public Color BgMainColor
	{
		get
		{
			return bgMainColor;
		}
		set
		{
			bgMainColor = value;
		}
	}

	public Color MainColor
	{
		get
		{
			return mainColor;
		}
		set
		{
			mainColor = value;
		}
	}

	public Color SubColor
	{
		get
		{
			return subColor;
		}
		set
		{
			subColor = value;
		}
	}

	public float Scale
	{
		get
		{
			return scale;
		}
		set
		{
			scale = value;
		}
	}

	public float FadeTime
	{
		get
		{
			return fadeTime;
		}
		set
		{
			fadeTime = value;
		}
	}

	public List<string> NoGrayoutCharacters
	{
		get
		{
			return noGrayoutCharacters;
		}
		set
		{
			noGrayoutCharacters = value;
		}
	}

	public bool EnableChangeOrder => enableChangeOrder;

	public int OrderOffset => orderOffset;

	private void Awake()
	{
		if (Engine != null)
		{
			Engine.Page.OnBeginPage.AddListener(OnBeginPage);
			Engine.Page.OnChangeText.AddListener(OnChangeText);
		}
	}

	private void OnBeginPage(AdvPage page)
	{
		pageBeginLayer = page.Engine.GraphicManager.CharacterManager.AllGraphicsLayers();
		if (mask == 0 && isChanged)
		{
			foreach (AdvGraphicLayer item in pageBeginLayer)
			{
				ChangeColor(item, isLightColor: true);
			}
			isChanged = false;
		}
		foreach (AdvGraphicLayer item2 in engine.GraphicManager.BgManager.AllGraphicsLayers())
		{
			ChangeColor(item2);
		}
	}

	private void OnChangeText(AdvPage page)
	{
		if (mask == 0)
		{
			return;
		}
		isChanged = true;
		AdvEngine advEngine = page.Engine;
		if (string.IsNullOrEmpty(page.CharacterLabel) && (Mask & LightingMask.NoChanageIfTextOnly) == LightingMask.NoChanageIfTextOnly)
		{
			return;
		}
		foreach (AdvGraphicLayer item in advEngine.GraphicManager.CharacterManager.AllGraphicsLayers())
		{
			if (!(item.DefaultObject == null))
			{
				bool flag = IsLightingCharacter(page, item);
				ChangeColor(item, flag);
				ChangeOrder(item, flag);
				mLightDict.set_Item(item, flag);
			}
		}
		foreach (AdvGraphicLayer item2 in advEngine.GraphicManager.BgManager.AllGraphicsLayers())
		{
			ChangeColor(item2);
		}
	}

	private void ChangeOrder(AdvGraphicLayer layer, bool isLighting)
	{
		if (EnableChangeOrder)
		{
			if (!defaultOrders.TryGetValue(layer, out var value))
			{
				value = layer.Canvas.sortingOrder;
				defaultOrders.Add(layer, layer.Canvas.sortingOrder);
			}
			layer.Canvas.sortingOrder = (isLighting ? (value + orderOffset) : value);
		}
	}

	private bool IsLightingCharacter(AdvPage page, AdvGraphicLayer layer)
	{
		_003C_003Ec__DisplayClass48_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass48_0();
		CS_0024_003C_003E8__locals8.layer = layer;
		if ((Mask & LightingMask.Talking) == LightingMask.Talking && CS_0024_003C_003E8__locals8.layer.DefaultObject.name == page.CharacterLabel)
		{
			UnityEngine.Debug.Log($"Mask : {Mask} {CS_0024_003C_003E8__locals8.layer.DefaultObject.name} == {page.CharacterLabel} !!");
			return true;
		}
		if ((Mask & LightingMask.Talking) == LightingMask.Talking && page.NoGrayOutLabels != null && page.NoGrayOutLabels.Contains(CS_0024_003C_003E8__locals8.layer.DefaultObject.name))
		{
			UnityEngine.Debug.Log(string.Format("Mask : {0} page.NoGrayOutLabels: {1} Contains : {2} !!", Mask, string.Join(",", page.NoGrayOutLabels), CS_0024_003C_003E8__locals8.layer.DefaultObject.name));
			return true;
		}
		if ((Mask & LightingMask.NewCharacerInPage) == LightingMask.NewCharacerInPage && pageBeginLayer.Find((AdvGraphicLayer x) => x != null && x.DefaultObject != null && x.DefaultObject.name == CS_0024_003C_003E8__locals8.layer.DefaultObject.name) == null)
		{
			UnityEngine.Debug.Log($"Mask : {Mask} ページ内の新規キャラ");
			return true;
		}
		if (NoGrayoutCharacters.Exists((string x) => x == CS_0024_003C_003E8__locals8.layer.DefaultObject.name))
		{
			UnityEngine.Debug.Log(string.Format("Mask : {0} NoGrayoutCharacters: {1} contains {2}", Mask, string.Join(",", NoGrayoutCharacters), CS_0024_003C_003E8__locals8.layer.DefaultObject.name));
			return true;
		}
		UnityEngine.Debug.Log($"Mask : {Mask} return false");
		return false;
	}

	private void ChangeColor(AdvGraphicLayer layer, bool isLightColor)
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in layer.CurrentGraphics)
		{
			AdvGraphicObject value = currentGraphic.Value;
			AdvEffectColor component = value.gameObject.GetComponent<AdvEffectColor>();
			if (component == null)
			{
				continue;
			}
			Vector3 localScale = component.GetComponent<AdvGraphicObject>().transform.localScale;
			Color color = mainColor;
			if (component.ScriptColor.Equals(commColor))
			{
				color = ((!isLightColor) ? disableCommColor : Color.white);
			}
			else
			{
				color = ((!isLightColor) ? subColor : mainColor);
			}
			if (!mLightDict.TryGetValue(layer, out var value2))
			{
				if (!isLightColor)
				{
					component.GetComponent<AdvGraphicObject>().transform.localScale = Vector3.Scale(localScale, Vector3.one * scale);
				}
			}
			else if (!value2 & isLightColor)
			{
				component.GetComponent<AdvGraphicObject>().transform.localScale = Vector3.Scale(localScale, Vector3.one / scale);
			}
			else if (value2 && !isLightColor)
			{
				component.GetComponent<AdvGraphicObject>().transform.localScale = Vector3.Scale(localScale, Vector3.one * scale);
			}
			if (FadeTime > 0f)
			{
				Color customColor = component.CustomColor;
				UnityEngine.Debug.Log($"{value.gameObject.name} : FadeColor(effect, from, toColor) from:{customColor.ToString()} to:{color}");
				StartCoroutine(FadeColor(component, customColor, color));
			}
			else
			{
				UnityEngine.Debug.Log($"{value.gameObject.name} : effect.CustomColor = {color}");
				component.CustomColor = color;
			}
		}
	}

	private void ChangeColor(AdvGraphicLayer layer)
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in layer.CurrentGraphics)
		{
			AdvEffectColor component = currentGraphic.Value.gameObject.GetComponent<AdvEffectColor>();
			if (!(component == null) && component.CustomColor != bgMainColor)
			{
				component.CustomColor = bgMainColor;
			}
		}
	}

	[IteratorStateMachine(typeof(_003CFadeColor_003Ed__51))]
	private IEnumerator FadeColor(AdvEffectColor effect, Color from, Color to)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CFadeColor_003Ed__51(0)
		{
			_003C_003E4__this = this,
			effect = effect,
			from = from,
			to = to
		};
	}
}
