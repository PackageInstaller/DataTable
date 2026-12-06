using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiCrossFadeRawImage")]
public class UguiCrossFadeRawImage : MonoBehaviour, IMeshModifier, IMaterialModifier
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public UguiCrossFadeRawImage _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass25_0()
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

		internal void _003CCrossFade_003Eb__0(Timer x)
		{
			_003C_003E4__this.Strengh = x.Time01Inverse;
		}

		internal void _003CCrossFade_003Eb__1(Timer x)
		{
			_003C_003E4__this.Target.material.DisableKeyword("CROSS_FADE");
			onComplete();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		public UguiCrossFadeRawImage _003C_003E4__this;

		public Action onComplete;

		public _003C_003Ec__DisplayClass26_0()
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

		internal void _003CRestart_003Eb__0(Timer x)
		{
			_003C_003E4__this.Strengh = x.Time01Inverse;
		}

		internal void _003CRestart_003Eb__1(Timer x)
		{
			_003C_003E4__this.Target.material.DisableKeyword("CROSS_FADE");
			onComplete();
		}
	}

	[SerializeField]
	private Texture fadeTexture;

	[SerializeField]
	[Range(0f, 1f)]
	private float strengh = 1f;

	protected Graphic target;

	private Timer timer;

	protected Material lastMaterial;

	protected Material corssFadeMaterial;

	public Texture FadeTexture
	{
		get
		{
			return fadeTexture;
		}
		set
		{
			if (!(fadeTexture == value))
			{
				fadeTexture = value;
				Target.SetVerticesDirty();
				Target.SetMaterialDirty();
			}
		}
	}

	private float Strengh
	{
		get
		{
			return strengh;
		}
		set
		{
			strengh = value;
			Target.SetMaterialDirty();
		}
	}

	public unsafe virtual Graphic Target
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEE*/;
		}
	}

	public Timer Timer
	{
		get
		{
			if (timer == null)
			{
				timer = gameObject.AddComponent<Timer>();
			}
			return timer;
		}
	}

	public Material Material
	{
		get
		{
			return Target.material;
		}
		set
		{
			Target.material = value;
		}
	}

	protected virtual void Awake()
	{
		lastMaterial = Target.material;
		corssFadeMaterial = new Material(ShaderManager.CrossFade);
		Material = corssFadeMaterial;
	}

	private void OnDestroy()
	{
		Material = lastMaterial;
		UnityEngine.Object.Destroy(corssFadeMaterial);
		UnityEngine.Object.Destroy(timer);
	}

	public void ModifyMesh(Mesh mesh)
	{
		using VertexHelper vertexHelper = new VertexHelper(mesh);
		ModifyMesh(vertexHelper);
		vertexHelper.FillMesh(mesh);
	}

	public void ModifyMesh(VertexHelper vh)
	{
		if (!(Target.mainTexture == null))
		{
			RebuildVertex(vh);
		}
	}

	public virtual void RebuildVertex(VertexHelper vh)
	{
		UIVertex vertex = default;
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			vh.PopulateUIVertex(ref vertex, i);
			vertex.uv1 = vertex.uv0;
			vh.SetUIVertex(vertex, i);
		}
	}

	public Material GetModifiedMaterial(Material baseMaterial)
	{
		baseMaterial.SetFloat("_Strength", Strengh);
		baseMaterial.SetTexture("_FadeTex", FadeTexture);
		return baseMaterial;
	}

	internal void CrossFade(Texture fadeTexture, float time, Action onComplete)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		FadeTexture = fadeTexture;
		Target.material.EnableKeyword("CROSS_FADE");
		Timer.StartTimer(time, Timer.Unscaled, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.Strengh = x.Time01Inverse;
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.Target.material.DisableKeyword("CROSS_FADE");
			CS_0024_003C_003E8__locals5.onComplete();
		});
	}

	internal void Restart(float time, Action onComplete)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.onComplete = onComplete;
		Timer.StartTimer(time, Timer.Unscaled, null, (Timer x) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.Strengh = x.Time01Inverse;
		}, (Timer x) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.Target.material.DisableKeyword("CROSS_FADE");
			CS_0024_003C_003E8__locals5.onComplete();
		});
	}
}
