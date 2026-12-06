using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Newtonsoft.Json;
using UnityEngine;

public class KW_SerializeData : ScriptableObject
{
	[CompilerGenerated]
	private sealed class BFCDIFMCKAM<T> where T : class
	{
		public KW_SerializeData _003C_003E4__this;

		public Action<T> callback;

		public BFCDIFMCKAM()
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

		internal void CLIIDMBHBLP(object o)
		{
			if (_003C_003E4__this.decompressTask != null && _003C_003E4__this.decompressTask.EJDNGDNKGOK())
			{
				byte[] bytes = _003C_003E4__this.decompressTask.KOBMOFCIPGB();
				T obj = JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(bytes));
				callback?.Invoke(obj);
				_003C_003E4__this.decompressTask.GCOIBHGFMOC();
				_003C_003E4__this.decompressTask = null;
				_003C_003E4__this.timer?.OFCHJEBIIKP();
			}
		}
	}

	public byte[] byteData;

	public List<KW_ShorelineWaves.ShorelineWaveInfo> shorelineWaveInfo;

	public IGEFBPHHHMP.OrthoDepthParams orthoDepthParams;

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

	public void LMJKIMMAKEA<T>(Action<T> JJKNCOLEFOO) where T : class
	{
		BFCDIFMCKAM<T> CS_0024_003C_003E8__locals9 = new BFCDIFMCKAM<T>();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		decompressTask = GGNOHBDAMCO.CPHAJOBJLKL(byteData);
		decompressTask.Start();
		timer?.OFCHJEBIIKP();
		timer = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.03f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.decompressTask != null && CS_0024_003C_003E8__locals9._003C_003E4__this.decompressTask.EJDNGDNKGOK())
			{
				byte[] bytes = CS_0024_003C_003E8__locals9._003C_003E4__this.decompressTask.KOBMOFCIPGB();
				T obj = JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(bytes));
				CS_0024_003C_003E8__locals9.callback?.Invoke(obj);
				CS_0024_003C_003E8__locals9._003C_003E4__this.decompressTask.GCOIBHGFMOC();
				CS_0024_003C_003E8__locals9._003C_003E4__this.decompressTask = null;
				CS_0024_003C_003E8__locals9._003C_003E4__this.timer?.OFCHJEBIIKP();
			}
		}, null, -1);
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

	public void EMIPHNEDBMN<T>(T GHPPLLDMHCB)
	{
		if (GHPPLLDMHCB is List<KW_ShorelineWaves.ShorelineWaveInfo>)
		{
			List<KW_ShorelineWaves.ShorelineWaveInfo> source = GHPPLLDMHCB as List<KW_ShorelineWaves.ShorelineWaveInfo>;
			shorelineWaveInfo = source.ToList();
		}
		string s = JsonConvert.SerializeObject(GHPPLLDMHCB);
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		byteData = DBIBNDAOKEI(bytes);
	}

	public T CPHAJOBJLKL<T>()
	{
		byte[] bytes = PJOFPDMBMMC(byteData);
		return JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(bytes));
	}

	public KW_SerializeData()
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
}
