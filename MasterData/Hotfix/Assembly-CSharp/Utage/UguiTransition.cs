using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiTransition")]
public class UguiTransition : MonoBehaviour, IMaterialModifier, IMeshModifier
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		public UguiTransition _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass37_0()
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

		internal void _003CRuleFadeIn_003Eb__0(Timer x)
		{
			_003C_003E4__this.Strengh = x.Time01Inverse;
		}

		internal void _003CRuleFadeIn_003Eb__1(Timer x)
		{
			_003C_003E4__this.Target.material = _003C_003E4__this.DefaultMaterial;
			UnityEngine.Object.Destroy(_003C_003E4__this.Timer);
			_003C_003E4__this.Timer = null;
			onComplete();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public UguiTransition _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass39_0()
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

		internal void _003CRuleFadeOut_003Eb__0(Timer x)
		{
			_003C_003E4__this.Strengh = x.Time01;
		}

		internal void _003CRuleFadeOut_003Eb__1(Timer x)
		{
			_003C_003E4__this.Target.material = _003C_003E4__this.DefaultMaterial;
			UnityEngine.Object.Destroy(_003C_003E4__this.Timer);
			_003C_003E4__this.Timer = null;
			onComplete();
		}
	}

	private Graphic target;

	[SerializeField]
	private Texture ruleTexture;

	[Range(0f, 1f)]
	[SerializeField]
	private float strengh;

	[SerializeField]
	[Range(0.001f, 1f)]
	private float vague = 0.2f;

	[SerializeField]
	private bool unscaledTime;

	public Graphic Target
	{
		get
		{
			if (target == null)
			{
				Target = GetComponent<Graphic>();
			}
			return target;
		}
		set
		{
			target = value;
			DefaultMaterial = target.material;
			Target.SetMaterialDirty();
		}
	}

	public Texture RuleTexture
	{
		get
		{
			return ruleTexture;
		}
		set
		{
			if (!(ruleTexture == value))
			{
				ruleTexture = value;
				Target.SetMaterialDirty();
			}
		}
	}

	public float Strengh
	{
		get
		{
			return strengh;
		}
		set
		{
			if (!Mathf.Approximately(strengh, value))
			{
				strengh = value;
				Target.SetMaterialDirty();
			}
		}
	}

	public float Vague
	{
		get
		{
			return vague;
		}
		set
		{
			if (!Mathf.Approximately(vague, value))
			{
				vague = value;
				Target.SetMaterialDirty();
			}
		}
	}

	public bool UnscaledTime
	{
		get
		{
			return unscaledTime;
		}
		set
		{
			unscaledTime = value;
		}
	}

	public bool IsPremultipliedAlpha { get; set; }

	private Material DefaultMaterial { get; set; }

	private Timer Timer { get; set; }

	private void Awake()
	{
		Target.SetAllDirty();
	}

	public void ModifyMesh(Mesh mesh)
	{
		using VertexHelper vertexHelper = new VertexHelper(mesh);
		ModifyMesh(vertexHelper);
		vertexHelper.FillMesh(mesh);
	}

	public void ModifyMesh(VertexHelper vh)
	{
		if (enabled)
		{
			Rect rect = Target.rectTransform.rect;
			Vector2 pivot = Target.rectTransform.pivot;
			float width = rect.width;
			float height = rect.height;
			UIVertex vertex = default;
			for (int i = 0; i < vh.currentVertCount; i++)
			{
				vh.PopulateUIVertex(ref vertex, i);
				vertex.uv1 = new Vector2(vertex.position.x / width + pivot.x, vertex.position.y / height + pivot.y);
				vh.SetUIVertex(vertex, i);
			}
		}
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		baseMaterial.SetFloat("_Strength", Strengh);
		baseMaterial.SetFloat("_Vague", Vague);
		baseMaterial.SetTexture("_RuleTex", RuleTexture);
		if (IsPremultipliedAlpha)
		{
			baseMaterial.SetInt("_SrcBlend", 1);
			baseMaterial.SetInt("_DstBlend", 5);
			baseMaterial.EnableKeyword("PREMULTIPLIED_ALPHA");
		}
		else
		{
			baseMaterial.SetInt("_SrcBlend", 5);
			baseMaterial.SetInt("_DstBlend", 10);
			baseMaterial.DisableKeyword("PREMULTIPLIED_ALPHA");
		}
		return baseMaterial;
	}

	public void RuleFadeIn(Texture texture, float vague, bool isPremultipliedAlpha, float time, Action onComplete)
	{
		RuleTexture = texture;
		Vague = vague;
		IsPremultipliedAlpha = isPremultipliedAlpha;
		RuleFadeIn(time, onComplete);
	}

	public void RuleFadeIn(float time, Action onComplete)
	{
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onComplete = onComplete;
		Target.material = new Material(ShaderManager.RuleFade);
		if (Timer != null)
		{
			Debug.LogError("MultipleFade");
		}
		Timer = gameObject.AddComponent<Timer>();
		Timer.StartTimer(time, UnscaledTime, (Timer x) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.Strengh = x.Time01Inverse;
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.Target.material = CS_0024_003C_003E8__locals8._003C_003E4__this.DefaultMaterial;
			UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals8._003C_003E4__this.Timer);
			CS_0024_003C_003E8__locals8._003C_003E4__this.Timer = null;
			CS_0024_003C_003E8__locals8.onComplete();
		});
	}

	public void RuleFadeOut(Texture texture, float vague, bool isPremultipliedAlpha, float time, Action onComplete)
	{
		RuleTexture = texture;
		Vague = vague;
		IsPremultipliedAlpha = isPremultipliedAlpha;
		RuleFadeOut(time, onComplete);
	}

	public void RuleFadeOut(float time, Action onComplete)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onComplete = onComplete;
		Target.material = new Material(ShaderManager.RuleFade);
		if (Timer != null)
		{
			Debug.LogError("MultipleFade");
		}
		Timer = gameObject.AddComponent<Timer>();
		Timer.StartTimer(time, UnscaledTime, (Timer x) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.Strengh = x.Time01;
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.Target.material = CS_0024_003C_003E8__locals8._003C_003E4__this.DefaultMaterial;
			UnityEngine.Object.Destroy(CS_0024_003C_003E8__locals8._003C_003E4__this.Timer);
			CS_0024_003C_003E8__locals8._003C_003E4__this.Timer = null;
			CS_0024_003C_003E8__locals8.onComplete();
		});
	}

	public void SKipRuleFade()
	{
		if (!(Timer == null))
		{
			Timer.SkipToEnd();
		}
	}
}
