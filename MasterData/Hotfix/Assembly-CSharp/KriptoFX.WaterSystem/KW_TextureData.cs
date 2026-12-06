using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

namespace KriptoFX.WaterSystem;

public class KW_TextureData : ScriptableObject
{
	[CompilerGenerated]
	private sealed class LAKPAMILEIK
	{
		public KW_TextureData _003C_003E4__this;

		public Action<UnityEngine.Object> callback;

		internal void CLIIDMBHBLP(object o)
		{
			if (_003C_003E4__this.decompressTask != null && _003C_003E4__this.decompressTask.EJDNGDNKGOK())
			{
				byte[] data = _003C_003E4__this.decompressTask.KOBMOFCIPGB();
				Texture2D texture2D = new Texture2D(_003C_003E4__this.width, _003C_003E4__this.height, _003C_003E4__this.format, _003C_003E4__this.mipChain, _003C_003E4__this.linear);
				texture2D.filterMode = _003C_003E4__this.filterMode;
				texture2D.wrapMode = _003C_003E4__this.wrapMode;
				texture2D.LoadRawTextureData(data);
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
				callback?.Invoke(texture2D);
				_003C_003E4__this.decompressTask.GCOIBHGFMOC();
				_003C_003E4__this.decompressTask = null;
				_003C_003E4__this.timer?.OFCHJEBIIKP();
			}
		}

		public LAKPAMILEIK()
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

	public bool isCreateByByte;

	public byte[] byteData;

	public int width;

	public int height;

	public TextureFormat format;

	public bool mipChain;

	public bool linear;

	public FilterMode filterMode;

	public TextureWrapMode wrapMode;

	private GGNOHBDAMCO decompressTask;

	private AJKNCHEJGEA timer;

	private void OnDestroy()
	{
		if (timer != null)
		{
			timer.OFCHJEBIIKP();
		}
	}

	private unsafe static byte[] PJOFPDMBMMC(byte[] DMLAAAJAFLL)
	{
		//Discarded unreachable code: IL_0007, IL_000f, IL_0015
		//IL_000c: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((long)/*Error near IL_000e: Stack underflow*/ <= 2764156994745547058L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0013: Stack underflow*/ <= /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0013: Invalid branch target*/;
	}

	public void PKBKGFGNFBL(Texture2D AJFJAIAOOCK)
	{
		isCreateByByte = false;
		filterMode = AJFJAIAOOCK.filterMode;
		wrapMode = AJFJAIAOOCK.wrapMode;
		mipChain = false;
		linear = true;
		format = AJFJAIAOOCK.format;
		width = AJFJAIAOOCK.width;
		height = AJFJAIAOOCK.height;
		byteData = AJFJAIAOOCK.GetRawTextureData();
		byteData = DBIBNDAOKEI(byteData);
	}

	public KW_TextureData()
	{
		//IL_0003: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PKBKGFGNFBL(byte[] CIGFNFKKPPN)
	{
		isCreateByByte = true;
		mipChain = false;
		linear = true;
		format = (TextureFormat)BitConverter.ToInt32(CIGFNFKKPPN, 0);
		width = BitConverter.ToInt32(CIGFNFKKPPN, 4);
		height = BitConverter.ToInt32(CIGFNFKKPPN, 8);
		byteData = new byte[CIGFNFKKPPN.Length - 12];
		Array.Copy(CIGFNFKKPPN, 12, byteData, 0, byteData.Length);
		byteData = DBIBNDAOKEI(byteData);
	}

	private static byte[] DBIBNDAOKEI(byte[] DMLAAAJAFLL)
	{
		//Discarded unreachable code: IL_0006, IL_000e
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Invalid branch target*/;
	}

	public Texture2D CPHAJOBJLKL(FilterMode NNAPDNBLMGH, TextureWrapMode NNHDFHCDKLF)
	{
		Texture2D texture2D = new Texture2D(width, height, format, mipChain, linear);
		texture2D.filterMode = NNAPDNBLMGH;
		texture2D.wrapMode = NNHDFHCDKLF;
		byte[] data = PJOFPDMBMMC(byteData);
		texture2D.LoadRawTextureData(data);
		texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
		return texture2D;
	}

	public void LMJKIMMAKEA(FilterMode NNAPDNBLMGH, TextureWrapMode NNHDFHCDKLF, Action<UnityEngine.Object> JJKNCOLEFOO)
	{
		LAKPAMILEIK CS_0024_003C_003E8__locals16 = new LAKPAMILEIK();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.callback = JJKNCOLEFOO;
		filterMode = NNAPDNBLMGH;
		wrapMode = NNHDFHCDKLF;
		decompressTask = GGNOHBDAMCO.CPHAJOBJLKL(byteData);
		decompressTask.Start();
		timer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.03f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals16._003C_003E4__this.decompressTask != null && CS_0024_003C_003E8__locals16._003C_003E4__this.decompressTask.EJDNGDNKGOK())
			{
				byte[] data = CS_0024_003C_003E8__locals16._003C_003E4__this.decompressTask.KOBMOFCIPGB();
				Texture2D texture2D = new Texture2D(CS_0024_003C_003E8__locals16._003C_003E4__this.width, CS_0024_003C_003E8__locals16._003C_003E4__this.height, CS_0024_003C_003E8__locals16._003C_003E4__this.format, CS_0024_003C_003E8__locals16._003C_003E4__this.mipChain, CS_0024_003C_003E8__locals16._003C_003E4__this.linear);
				texture2D.filterMode = CS_0024_003C_003E8__locals16._003C_003E4__this.filterMode;
				texture2D.wrapMode = CS_0024_003C_003E8__locals16._003C_003E4__this.wrapMode;
				texture2D.LoadRawTextureData(data);
				texture2D.Apply(updateMipmaps: false, makeNoLongerReadable: true);
				CS_0024_003C_003E8__locals16.callback?.Invoke(texture2D);
				CS_0024_003C_003E8__locals16._003C_003E4__this.decompressTask.GCOIBHGFMOC();
				CS_0024_003C_003E8__locals16._003C_003E4__this.decompressTask = null;
				CS_0024_003C_003E8__locals16._003C_003E4__this.timer?.OFCHJEBIIKP();
			}
		}, null, -1);
	}
}
