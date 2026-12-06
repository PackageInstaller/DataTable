using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class ICDJPIEKIAK<T> : ACHKLOFNALC
{
	[CompilerGenerated]
	private readonly int ILODDGHMODG__BackingField;

	[CompilerGenerated]
	private readonly CPDBKCMFDLG NPCCOJBJBDD__BackingField;

	[CompilerGenerated]
	private T MAICLACKNFK__BackingField;

	[CompilerGenerated]
	private T CPOPCJCPLFP__BackingField;

	[CompilerGenerated]
	private bool FBKPLLNHBAK__BackingField;

	public int OPPJLAANDMD
	{
		[CompilerGenerated]
		get
		{
			return ILODDGHMODG__BackingField;
		}
	}

	public CPDBKCMFDLG HDCHGNJBKCA
	{
		[CompilerGenerated]
		get
		{
			return NPCCOJBJBDD__BackingField;
		}
	}

	public T CECDBGDAFON
	{
		[CompilerGenerated]
		get
		{
			return MAICLACKNFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MAICLACKNFK__BackingField = value;
		}
	}

	public T GALHNFJAGAI
	{
		[CompilerGenerated]
		get
		{
			return CPOPCJCPLFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPOPCJCPLFP__BackingField = value;
		}
	}

	public bool FDBHPAKGEKP
	{
		[CompilerGenerated]
		get
		{
			return FBKPLLNHBAK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FBKPLLNHBAK__BackingField = value;
		}
	}

	public void IPCEFHOMJNN(Material GBHHJDCNCLH)
	{
		if (!(GBHHJDCNCLH == null))
		{
			KNACHEDNCKE(GBHHJDCNCLH, CECDBGDAFON);
		}
	}

	public bool HDOHPFPFFIF()
	{
		if (!FDBHPAKGEKP)
		{
			return true;
		}
		return EqualityComparer<T>.Default.Equals(CECDBGDAFON, GALHNFJAGAI);
	}

	public ICDJPIEKIAK(int FEDMEPKKFNC, CPDBKCMFDLG NKDPKJDDACC)
	{
		ILODDGHMODG__BackingField = FEDMEPKKFNC;
		NPCCOJBJBDD__BackingField = NKDPKJDDACC;
		FDBHPAKGEKP = false;
	}

	private void KNACHEDNCKE(Material GBHHJDCNCLH, T IMBDBDFDNLH)
	{
		if (GBHHJDCNCLH == null)
		{
			return;
		}
		switch (HDCHGNJBKCA)
		{
		case CPDBKCMFDLG.Float:
			if (typeof(T) == typeof(float))
			{
				GBHHJDCNCLH.SetFloat(OPPJLAANDMD, Unsafe.As<T, float>(ref IMBDBDFDNLH));
			}
			break;
		case CPDBKCMFDLG.Int:
			if (typeof(T) == typeof(int))
			{
				GBHHJDCNCLH.SetInt(OPPJLAANDMD, Unsafe.As<T, int>(ref IMBDBDFDNLH));
			}
			break;
		case CPDBKCMFDLG.Color:
			if (typeof(T) == typeof(Color))
			{
				GBHHJDCNCLH.SetColor(OPPJLAANDMD, Unsafe.As<T, Color>(ref IMBDBDFDNLH));
			}
			break;
		case CPDBKCMFDLG.Vector:
			if (typeof(T) == typeof(Vector4))
			{
				GBHHJDCNCLH.SetVector(OPPJLAANDMD, Unsafe.As<T, Vector4>(ref IMBDBDFDNLH));
			}
			break;
		case CPDBKCMFDLG.Texture:
			if (typeof(T) == typeof(Texture))
			{
				GBHHJDCNCLH.SetTexture(OPPJLAANDMD, Unsafe.As<T, Texture>(ref IMBDBDFDNLH));
			}
			break;
		case CPDBKCMFDLG.Matrix:
			if (typeof(T) == typeof(Matrix4x4))
			{
				GBHHJDCNCLH.SetMatrix(OPPJLAANDMD, Unsafe.As<T, Matrix4x4>(ref IMBDBDFDNLH));
			}
			break;
		default:
			LoggerHelper.Error($"Unsupported property type: {HDCHGNJBKCA}");
			break;
		}
	}

	public void HEFNMPNECFI(T IMBDBDFDNLH)
	{
		CECDBGDAFON = IMBDBDFDNLH;
	}

	public bool DPLHANJFICF()
	{
		return EqualityComparer<T>.Default.Equals(CECDBGDAFON, default);
	}

	public void CECPANONFJG(Material GBHHJDCNCLH)
	{
		if (!(GBHHJDCNCLH == null) && FDBHPAKGEKP)
		{
			KNACHEDNCKE(GBHHJDCNCLH, GALHNFJAGAI);
			CECDBGDAFON = GALHNFJAGAI;
		}
	}

	public T BDCJABPHONE()
	{
		return CECDBGDAFON;
	}

	public void CBIJBLEIPNJ(Material GBHHJDCNCLH)
	{
		if (!(GBHHJDCNCLH == null) && !FDBHPAKGEKP)
		{
			GALHNFJAGAI = MCDKNBNHFGC(GBHHJDCNCLH);
			FDBHPAKGEKP = true;
		}
	}

	public void GGMBBFPLMHH()
	{
		CECDBGDAFON = default;
		FDBHPAKGEKP = false;
	}

	private T MCDKNBNHFGC(Material GBHHJDCNCLH)
	{
		if (GBHHJDCNCLH == null)
		{
			return default;
		}
		switch (HDCHGNJBKCA)
		{
		case CPDBKCMFDLG.Float:
			if (typeof(T) == typeof(float))
			{
				return Unsafe.As<float, T>(ref Unsafe.AsRef<float>(GBHHJDCNCLH.GetFloat(OPPJLAANDMD)));
			}
			break;
		case CPDBKCMFDLG.Int:
			if (typeof(T) == typeof(int))
			{
				return Unsafe.As<int, T>(ref Unsafe.AsRef<int>(GBHHJDCNCLH.GetInt(OPPJLAANDMD)));
			}
			break;
		case CPDBKCMFDLG.Color:
			if (typeof(T) == typeof(Color))
			{
				return Unsafe.As<Color, T>(ref Unsafe.AsRef<Color>(GBHHJDCNCLH.GetColor(OPPJLAANDMD)));
			}
			break;
		case CPDBKCMFDLG.Vector:
			if (typeof(T) == typeof(Vector4))
			{
				return Unsafe.As<Vector4, T>(ref Unsafe.AsRef<Vector4>(GBHHJDCNCLH.GetVector(OPPJLAANDMD)));
			}
			break;
		case CPDBKCMFDLG.Texture:
			if (typeof(T) == typeof(Texture))
			{
				return Unsafe.As<Texture, T>(ref Unsafe.AsRef<Texture>(GBHHJDCNCLH.GetTexture(OPPJLAANDMD)));
			}
			break;
		case CPDBKCMFDLG.Matrix:
			if (typeof(T) == typeof(Matrix4x4))
			{
				return Unsafe.As<Matrix4x4, T>(ref Unsafe.AsRef<Matrix4x4>(GBHHJDCNCLH.GetMatrix(OPPJLAANDMD)));
			}
			break;
		}
		LoggerHelper.Error($"Unsupported property type combination: {HDCHGNJBKCA} with {typeof(T)}");
		return default;
	}
}
