using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

namespace CustomLive2d;

[CreateAssetMenu(menuName = "CustomLive2d/Mask Texture")]
public sealed class CustomLive2dMaskTexture : ScriptableObject, NPIFGPOMPOA
{
	private struct NBHDDOKOGBD
	{
		public GJGBLCFPDPB FOGGPDJOKBP;

		public BLGNPFKCDEM[] PMMLNLDHHBI;
	}

	[CompilerGenerated]
	private sealed class KOLEGJHPGMD
	{
		public GJGBLCFPDPB source;

		public KOLEGJHPGMD()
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

		internal bool CKBFEIKBGGF(NBHDDOKOGBD i)
		{
			return i.FOGGPDJOKBP == source;
		}
	}

	[CompilerGenerated]
	private sealed class BLDKELIAIJF
	{
		public NPIFGPOMPOA source;

		internal bool MAHAMGEMGAM(NBHDDOKOGBD i)
		{
			return i.FOGGPDJOKBP == source;
		}

		public BLDKELIAIJF()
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
	}

	[HideInInspector]
	[SerializeField]
	private int _size = 1024;

	[HideInInspector]
	[SerializeField]
	private int _subdivisions = 3;

	[CompilerGenerated]
	private KDLPIMIBAGB CJEJJBKGJFO__BackingField;

	private RenderTexture _renderTexture;

	[CompilerGenerated]
	private List<NBHDDOKOGBD> HBHGAGKIGFE__BackingField;

	public static CustomLive2dMaskTexture GlobalMaskTexture => Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<CustomLive2dMaskTexture>("Live2D/Custom/GlobalMaskTexture.asset");

	public int Size
	{
		get
		{
			return _size;
		}
		set
		{
			if (value != _size)
			{
				_size = value;
				LEHDGIONEAN();
			}
		}
	}

	public int Channels
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public int Subdivisions
	{
		get
		{
			return _subdivisions;
		}
		set
		{
			if (value != _subdivisions)
			{
				_subdivisions = value;
				LEHDGIONEAN();
			}
		}
	}

	private KDLPIMIBAGB TilePool
	{
		[CompilerGenerated]
		get
		{
			return CJEJJBKGJFO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CJEJJBKGJFO__BackingField = value;
		}
	}

	private RenderTexture RenderTexture
	{
		get
		{
			if (_renderTexture == null)
			{
				LEHDGIONEAN();
			}
			return _renderTexture;
		}
		set
		{
			_renderTexture = value;
		}
	}

	private List<NBHDDOKOGBD> Sources
	{
		[CompilerGenerated]
		get
		{
			return HBHGAGKIGFE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBHGAGKIGFE__BackingField = value;
		}
	}

	private bool IsRevived
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool ContainsSources
	{
		get
		{
			if (Sources != null)
			{
				return Sources.Count > 0;
			}
			return false;
		}
	}

	private void LEHDGIONEAN()
	{
		RenderTexture = new RenderTexture(Size, Size, 0, RenderTextureFormat.ARGB32);
		RenderTexture.name = $"AdvCreated + {Random.Range(0, 10000)} ";
		TilePool = new KDLPIMIBAGB(Subdivisions, Channels);
		FDBLHDMLPNM();
	}

	private void MHFELNFCEPF()
	{
		if (!IsRevived)
		{
			LEHDGIONEAN();
		}
	}

	public void GCOIBHGFMOC()
	{
		CustomLive2dMaskCommandBuffer.GHIJELLBCPD(this);
		if (_renderTexture != null)
		{
			_renderTexture.Release();
			Object.Destroy(_renderTexture);
		}
	}

	public void LPGHBBNLIFA()
	{
		CustomLive2dMaskCommandBuffer.MAHFNHPAOED(this);
	}

	private void FDBLHDMLPNM()
	{
		if (ContainsSources)
		{
			for (int i = 0; i < Sources.Count; i++)
			{
				NBHDDOKOGBD value = Sources.get_Item(i);
				value.PMMLNLDHHBI = TilePool.ADBLJCIADNM(value.FOGGPDJOKBP.KAHMJOIKLON());
				value.FOGGPDJOKBP.KEJJGEPFKKH(value.PMMLNLDHHBI);
				Sources.set_Item(i, value);
			}
		}
	}

	public void GHIJELLBCPD(NPIFGPOMPOA IMJEPJKHLDA)
	{
		BLDKELIAIJF CS_0024_003C_003E8__locals2 = new BLDKELIAIJF();
		CS_0024_003C_003E8__locals2.source = IMJEPJKHLDA;
		if (ContainsSources)
		{
			int num = Sources.FindIndex((NBHDDOKOGBD i) => i.FOGGPDJOKBP == CS_0024_003C_003E8__locals2.source);
			if (num != -1)
			{
				Sources.RemoveAt(num);
			}
		}
	}

	public void MAHFNHPAOED(GJGBLCFPDPB IMJEPJKHLDA)
	{
		KOLEGJHPGMD CS_0024_003C_003E8__locals5 = new KOLEGJHPGMD();
		CS_0024_003C_003E8__locals5.source = IMJEPJKHLDA;
		MHFELNFCEPF();
		if (Sources == null)
		{
			Sources = new List<NBHDDOKOGBD>();
		}
		else if (Sources.FindIndex((NBHDDOKOGBD i) => i.FOGGPDJOKBP == CS_0024_003C_003E8__locals5.source) != -1)
		{
			return;
		}
		NBHDDOKOGBD item = new NBHDDOKOGBD
		{
			FOGGPDJOKBP = CS_0024_003C_003E8__locals5.source,
			PMMLNLDHHBI = TilePool.ADBLJCIADNM(CS_0024_003C_003E8__locals5.source.KAHMJOIKLON())
		};
		Sources.Add(item);
		CS_0024_003C_003E8__locals5.source.KEJJGEPFKKH(item.PMMLNLDHHBI);
	}

	[SpecialName]
	public static Texture MEKONCAOKFG(CustomLive2dMaskTexture IMBDBDFDNLH)
	{
		return IMBDBDFDNLH.RenderTexture;
	}

	private void BDGMFGGIEIP(CommandBuffer EJAPKFKLGAL)
	{
		if (ContainsSources)
		{
			EJAPKFKLGAL.SetRenderTarget(RenderTexture);
			EJAPKFKLGAL.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
			for (int i = 0; i < Sources.Count; i++)
			{
				Sources.get_Item(i).FOGGPDJOKBP.KNBGDEAFGPH(EJAPKFKLGAL);
			}
		}
	}

	void NPIFGPOMPOA.KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BDGMFGGIEIP
		this.BDGMFGGIEIP(EJAPKFKLGAL);
	}
}
