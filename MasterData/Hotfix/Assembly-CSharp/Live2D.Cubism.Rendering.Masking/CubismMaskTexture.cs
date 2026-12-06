using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;

namespace Live2D.Cubism.Rendering.Masking;

[CreateAssetMenu(menuName = "Live2D Cubism/Mask Texture")]
public sealed class CubismMaskTexture : ScriptableObject, FEPHOHAPFGL
{
	private struct JMEEEGCPBOD
	{
		public NHLONLBJELL FOGGPDJOKBP;

		public CBKOCBNOIIN[] PMMLNLDHHBI;
	}

	[CompilerGenerated]
	private sealed class DCHAPKMCECM
	{
		public NHLONLBJELL source;

		public DCHAPKMCECM()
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

		internal bool CKBFEIKBGGF(JMEEEGCPBOD i)
		{
			return i.FOGGPDJOKBP == source;
		}
	}

	[CompilerGenerated]
	private sealed class ANKJFFEDMMD
	{
		public NHLONLBJELL source;

		public ANKJFFEDMMD()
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

		internal bool MAHAMGEMGAM(JMEEEGCPBOD i)
		{
			return i.FOGGPDJOKBP == source;
		}
	}

	[HideInInspector]
	[SerializeField]
	private int _size = 1024;

	[SerializeField]
	[HideInInspector]
	private int _subdivisions = 3;

	[CompilerGenerated]
	private IEPOGLHELGJ CJEJJBKGJFO__BackingField;

	private RenderTexture _renderTexture;

	[CompilerGenerated]
	private List<JMEEEGCPBOD> HBHGAGKIGFE__BackingField;

	public static CubismMaskTexture GlobalMaskTexture => Singleton<JIHMNDGPNMF>.Instance.EKFIJHICOJE<CubismMaskTexture>("Live2D/Cubism/GlobalMaskTexture.asset");

	public int Size
	{
		get
		{
			return _size;
		}
		set
		{
			if (value != _size && value.IFAKNKDEOGB())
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

	private IEPOGLHELGJ TilePool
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

	private List<JMEEEGCPBOD> Sources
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

	private bool IsRevived => TilePool != null;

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

	private void OnEnable()
	{
		CubismMaskCommandBuffer.MAHFNHPAOED(this);
	}

	[SpecialName]
	public static Texture MEKONCAOKFG(CubismMaskTexture IMBDBDFDNLH)
	{
		return IMBDBDFDNLH.RenderTexture;
	}

	private void OnDestroy()
	{
		CubismMaskCommandBuffer.GHIJELLBCPD(this);
	}

	public void GHIJELLBCPD(NHLONLBJELL IMJEPJKHLDA)
	{
		ANKJFFEDMMD CS_0024_003C_003E8__locals2 = new ANKJFFEDMMD();
		CS_0024_003C_003E8__locals2.source = IMJEPJKHLDA;
		if (ContainsSources)
		{
			int num = Sources.FindIndex((JMEEEGCPBOD i) => i.FOGGPDJOKBP == CS_0024_003C_003E8__locals2.source);
			if (num != -1)
			{
				TilePool.DDDNEPPNIPJ(Sources.get_Item(num).PMMLNLDHHBI);
				Sources.RemoveAt(num);
			}
		}
	}

	private void HEOCPHODEIM(CommandBuffer EJAPKFKLGAL)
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

	void FEPHOHAPFGL.KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		//ILSpy generated this explicit interface implementation from .override directive in HEOCPHODEIM
		this.HEOCPHODEIM(EJAPKFKLGAL);
	}

	public void MAHFNHPAOED(NHLONLBJELL IMJEPJKHLDA)
	{
		DCHAPKMCECM CS_0024_003C_003E8__locals5 = new DCHAPKMCECM();
		CS_0024_003C_003E8__locals5.source = IMJEPJKHLDA;
		MHFELNFCEPF();
		if (Sources == null)
		{
			Sources = new List<JMEEEGCPBOD>();
		}
		else if (Sources.FindIndex((JMEEEGCPBOD i) => i.FOGGPDJOKBP == CS_0024_003C_003E8__locals5.source) != -1)
		{
			return;
		}
		JMEEEGCPBOD item = new JMEEEGCPBOD
		{
			FOGGPDJOKBP = CS_0024_003C_003E8__locals5.source,
			PMMLNLDHHBI = TilePool.ADBLJCIADNM(CS_0024_003C_003E8__locals5.source.KAHMJOIKLON())
		};
		Sources.Add(item);
		CS_0024_003C_003E8__locals5.source.KEJJGEPFKKH(item.PMMLNLDHHBI);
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
		if (_renderTexture != null)
		{
			_renderTexture.Release();
			Object.Destroy(_renderTexture);
		}
	}

	private void LEHDGIONEAN()
	{
		RenderTexture = new RenderTexture(Size, Size, 0, RenderTextureFormat.ARGB32);
		RenderTexture.name = $"AdvCreated + {Random.Range(0, 10000)} ";
		TilePool = new IEPOGLHELGJ(Subdivisions, Channels);
		FDBLHDMLPNM();
	}

	private void FDBLHDMLPNM()
	{
		if (ContainsSources)
		{
			for (int i = 0; i < Sources.Count; i++)
			{
				JMEEEGCPBOD value = Sources.get_Item(i);
				value.PMMLNLDHHBI = TilePool.ADBLJCIADNM(value.FOGGPDJOKBP.KAHMJOIKLON());
				value.FOGGPDJOKBP.KEJJGEPFKKH(value.PMMLNLDHHBI);
				Sources.set_Item(i, value);
			}
		}
	}
}
