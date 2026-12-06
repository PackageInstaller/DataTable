using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MCKDKOLAOEB
{
	public abstract class ANINKHPPHEN
	{
		private MCKDKOLAOEB NMGCOOPOPMG;

		public int POBECHAPKKJ => NMGCOOPOPMG.POBECHAPKKJ;

		public int CJPOELDKIHG => NMGCOOPOPMG.CJPOELDKIHG;

		protected bool PGKNDEDDHGL()
		{
			return NMGCOOPOPMG.MDDBFCFKLEK;
		}

		public ANINKHPPHEN(MCKDKOLAOEB NAKDHOEPBKA)
		{
			NMGCOOPOPMG = NAKDHOEPBKA;
		}

		public virtual void IIPNDDHJLKN()
		{
			DCLOFOAMGCK dCLOFOAMGCK = NMPNBBMHDNH();
			GUI.contentColor = ((NMGCOOPOPMG.EGFPHNGPKHJ == dCLOFOAMGCK) ? Color.white : Color.gray);
			if (GUILayout.Button(IBBCCIFKNNG(dCLOFOAMGCK.ToString()), GUILayout.Height(40f)))
			{
				NMGCOOPOPMG.EGFPHNGPKHJ = dCLOFOAMGCK;
			}
		}

		public abstract void LJBAPOOLLCD();

		public virtual void FAGHHFMMNLH()
		{
		}

		protected string IBBCCIFKNNG(string JJHIEGJDPCP)
		{
			return NMGCOOPOPMG.IBBCCIFKNNG(JJHIEGJDPCP);
		}

		public abstract DCLOFOAMGCK NMPNBBMHDNH();

		public virtual void OONPKLNIDAK()
		{
		}

		public virtual void CGECMKLPJAO()
		{
		}
	}

	[CompilerGenerated]
	private int OBLEADKAJNP__BackingField;

	[CompilerGenerated]
	private int BCCKGMJMMMJ__BackingField = 60;

	[CompilerGenerated]
	private int BONKDELJLBO__BackingField;

	private Dictionary<DCLOFOAMGCK, ANINKHPPHEN> LNMBLDPNKAO = new Dictionary<DCLOFOAMGCK, ANINKHPPHEN>();

	private GUISkin OFEODGCDINA;

	private bool MDDBFCFKLEK;

	private Rect GJFMADCLBMG;

	private Rect OHOGOKMPHPC;

	private Rect KNEEADPAJKM;

	private bool CPGHEBOKMPA;

	private DCLOFOAMGCK LLHKHJLGIGO;

	private Color LDJMKDBBCHG = Color.white;

	private float BKNLCGGMFCL;

	private int OKBALBEDCGA;

	private Dictionary<string, string> ODPNGBJACNP = new Dictionary<string, string>();

	private float ECGEINBKHJI = 0.5f;

	public DCLOFOAMGCK EGFPHNGPKHJ
	{
		get
		{
			return LLHKHJLGIGO;
		}
		private set
		{
			if (LLHKHJLGIGO != value)
			{
				LLHKHJLGIGO = value;
				ODCBCLAGCEA(LLHKHJLGIGO)?.CGECMKLPJAO();
			}
		}
	}

	public int NBHAONPHDKD
	{
		[CompilerGenerated]
		get
		{
			return OBLEADKAJNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBLEADKAJNP__BackingField = value;
		}
	}

	public int POBECHAPKKJ
	{
		[CompilerGenerated]
		get
		{
			return BCCKGMJMMMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BCCKGMJMMMJ__BackingField = value;
		}
	}

	public int CJPOELDKIHG
	{
		[CompilerGenerated]
		get
		{
			return BONKDELJLBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BONKDELJLBO__BackingField = value;
		}
	}

	public void BINIAANHKLG()
	{
		if (LNMBLDPNKAO != null)
		{
			MAGKHCLOIFE((ANINKHPPHEN element) =>
			{
				element.OONPKLNIDAK();
			});
			LNMBLDPNKAO.Clear();
		}
	}

	public void FAGHHFMMNLH(GUISkin IJANCPEJPBA, bool OKKPOFJAMFP)
	{
		OFEODGCDINA = IJANCPEJPBA;
		MDDBFCFKLEK = OKKPOFJAMFP;
		GJFMADCLBMG = new Rect((float)Screen.width * ECGEINBKHJI, 0f, 10000f, 20f);
		OHOGOKMPHPC = new Rect((float)Screen.width * ECGEINBKHJI, 0f, 100f, 60f);
		KNEEADPAJKM = new Rect((float)Screen.width * ECGEINBKHJI, 0f, 800f, 600f);
		GJFMADCLBMG.x -= GJFMADCLBMG.width * 0.5f;
		OHOGOKMPHPC.x -= OHOGOKMPHPC.width * 0.5f;
		KNEEADPAJKM.x -= KNEEADPAJKM.width * 0.5f;
		IIABLAMBJKK();
		LNMBLDPNKAO.Add(DCLOFOAMGCK.DebugCenter, new JMOBNGKNFPJ(this));
		MAGKHCLOIFE((ANINKHPPHEN element) =>
		{
			element.FAGHHFMMNLH();
		});
	}

	private void JKGCBNJBILA(int CPLGBIHCNNA)
	{
		GUI.DragWindow(GJFMADCLBMG);
		GUILayout.BeginHorizontal();
		GUI.contentColor = LDJMKDBBCHG;
		if (GUILayout.Button(string.Format("{0}: {1}", IBBCCIFKNNG("FPS"), NBHAONPHDKD), GUILayout.Height(40f)))
		{
			CPGHEBOKMPA = false;
			GHJHAHDHLDE();
		}
		MAGKHCLOIFE((ANINKHPPHEN element) =>
		{
			element.IIPNDDHJLKN();
		});
		GUILayout.EndHorizontal();
		ODCBCLAGCEA(LLHKHJLGIGO)?.LJBAPOOLLCD();
	}

	private void MAGKHCLOIFE<TCom>(Action<TCom> EKKHGACDHMG)
	{
		if (LNMBLDPNKAO == null || LNMBLDPNKAO.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<DCLOFOAMGCK, ANINKHPPHEN> item in LNMBLDPNKAO)
		{
			if (item.Value is TCom obj)
			{
				EKKHGACDHMG(obj);
			}
		}
	}

	public void GHJHAHDHLDE()
	{
	}

	public ANINKHPPHEN ODCBCLAGCEA(DCLOFOAMGCK CDELEFFMPDL)
	{
		if (LNMBLDPNKAO.TryGetValue(CDELEFFMPDL, out var value))
		{
			return value;
		}
		return null;
	}

	public void ABCJHFGDICD()
	{
		float num = Time.realtimeSinceStartup - BKNLCGGMFCL;
		OKBALBEDCGA++;
		if (num > 1f)
		{
			NBHAONPHDKD = (int)((float)OKBALBEDCGA / num);
			OKBALBEDCGA = 0;
			BKNLCGGMFCL = Time.realtimeSinceStartup;
			if (NBHAONPHDKD > CJPOELDKIHG)
			{
				CJPOELDKIHG = NBHAONPHDKD;
			}
			if (NBHAONPHDKD < POBECHAPKKJ)
			{
				POBECHAPKKJ = NBHAONPHDKD;
			}
		}
	}

	private string IBBCCIFKNNG(string JJHIEGJDPCP)
	{
		if (MDDBFCFKLEK && ODPNGBJACNP.ContainsKey(JJHIEGJDPCP))
		{
			return ODPNGBJACNP.get_Item(JJHIEGJDPCP);
		}
		return JJHIEGJDPCP;
	}

	public void BEGKLNCAFOL()
	{
		GUI.skin = OFEODGCDINA;
		if (CPGHEBOKMPA)
		{
			KNEEADPAJKM = GUI.Window(0, KNEEADPAJKM, JKGCBNJBILA, IBBCCIFKNNG("DEBUGGER"));
			if (KNEEADPAJKM.x < 0f)
			{
				KNEEADPAJKM.x = 0f;
			}
			else if (KNEEADPAJKM.x + KNEEADPAJKM.width > (float)Screen.width)
			{
				KNEEADPAJKM.x = (float)Screen.width - KNEEADPAJKM.width;
			}
			if (KNEEADPAJKM.y < 0f)
			{
				KNEEADPAJKM.y = 0f;
			}
			else if (KNEEADPAJKM.y + KNEEADPAJKM.height > (float)Screen.height)
			{
				KNEEADPAJKM.y = (float)Screen.height - KNEEADPAJKM.height;
			}
		}
		else
		{
			OHOGOKMPHPC = GUI.Window(0, OHOGOKMPHPC, LIJBLLIDGLC, IBBCCIFKNNG("DEBUGGER"));
			if (OHOGOKMPHPC.x < 0f)
			{
				OHOGOKMPHPC.x = 0f;
			}
			else if (OHOGOKMPHPC.x + OHOGOKMPHPC.width > (float)Screen.width)
			{
				OHOGOKMPHPC.x = (float)Screen.width - OHOGOKMPHPC.width;
			}
			if (OHOGOKMPHPC.y < 0f)
			{
				OHOGOKMPHPC.y = 0f;
			}
			else if (OHOGOKMPHPC.y + OHOGOKMPHPC.height > (float)Screen.height)
			{
				OHOGOKMPHPC.y = (float)Screen.height - OHOGOKMPHPC.height;
			}
		}
	}

	private void LIJBLLIDGLC(int CPLGBIHCNNA)
	{
		GUI.DragWindow(GJFMADCLBMG);
		GUI.contentColor = LDJMKDBBCHG;
		if (GUILayout.Button(string.Format("{0}: {1}", IBBCCIFKNNG("FPS"), NBHAONPHDKD), GUILayout.Width(80f), GUILayout.Height(30f)))
		{
			CPGHEBOKMPA = true;
			GHJHAHDHLDE();
		}
		GUI.contentColor = Color.white;
	}

	private void IIABLAMBJKK()
	{
		ODPNGBJACNP.Add("DEBUGGER", "调试器");
		ODPNGBJACNP.Add("FPS", "帧率");
		ODPNGBJACNP.Add("Console", "控制台");
		ODPNGBJACNP.Add("Scene", "场景");
		ODPNGBJACNP.Add("Memory", "内存");
		ODPNGBJACNP.Add("DrawCall", "绘制");
		ODPNGBJACNP.Add("System", "系统");
		ODPNGBJACNP.Add("Screen", "屏幕");
		ODPNGBJACNP.Add("Quality", "质量");
		ODPNGBJACNP.Add("Time", "时间");
		ODPNGBJACNP.Add("Environment", "环境");
		ODPNGBJACNP.Add("Information", "信息");
		ODPNGBJACNP.Add("Clear", "清除");
		ODPNGBJACNP.Add("Info", "常规信息");
		ODPNGBJACNP.Add("Warning", "警告日志");
		ODPNGBJACNP.Add("Error", "错误日志");
		ODPNGBJACNP.Add("Fatal", "致命错误");
		ODPNGBJACNP.Add("Refresh", "刷新");
		ODPNGBJACNP.Add("Hierarchy", "场景内的所有物体");
		ODPNGBJACNP.Add("Search", "查找");
		ODPNGBJACNP.Add("Active", "激活");
		ODPNGBJACNP.Add("Look at", "看向他");
		ODPNGBJACNP.Add("Delete", "删除");
		ODPNGBJACNP.Add("Tag", "标签");
		ODPNGBJACNP.Add("Layer", "层级");
		ODPNGBJACNP.Add("Inspector", "当前选中物体的组件");
		ODPNGBJACNP.Add("Add Component", "添加组件");
		ODPNGBJACNP.Add("Delete Component", "删除组件");
		ODPNGBJACNP.Add("No Debugger GUI!", "此组件没有可用的调试器界面！");
		ODPNGBJACNP.Add("Total Memory", "总内存");
		ODPNGBJACNP.Add("Used Memory", "已使用的内存");
		ODPNGBJACNP.Add("Free Memory", "空闲的内存");
		ODPNGBJACNP.Add("Total Mono Memory", "总的托管堆内存");
		ODPNGBJACNP.Add("Used Mono Memory", "已使用的托管堆内存");
		ODPNGBJACNP.Add("Min", "最小值");
		ODPNGBJACNP.Add("Max", "最大值");
		ODPNGBJACNP.Add("Unload unused resources", "卸载未使用的资源");
		ODPNGBJACNP.Add("Garbage Collection", "进行一次垃圾回收");
		ODPNGBJACNP.Add("DrawCalls", "绘制次数");
		ODPNGBJACNP.Add("Batches", "批处理次数");
		ODPNGBJACNP.Add("Static Batched DrawCalls", "静态批处理绘制次数");
		ODPNGBJACNP.Add("Static Batches", "静态批处理次数");
		ODPNGBJACNP.Add("Dynamic Batched DrawCalls", "动态批处理绘制次数");
		ODPNGBJACNP.Add("Dynamic Batches", "动态批处理次数");
		ODPNGBJACNP.Add("Triangles", "三角面总数");
		ODPNGBJACNP.Add("Vertices", "顶点总数");
		ODPNGBJACNP.Add("Operating System", "操作系统");
		ODPNGBJACNP.Add("System Memory", "系统内存");
		ODPNGBJACNP.Add("Processor", "处理器");
		ODPNGBJACNP.Add("Number Of Processor", "处理器数量");
		ODPNGBJACNP.Add("Graphics Device Name", "显卡名称");
		ODPNGBJACNP.Add("Graphics Device Type", "显卡类型");
		ODPNGBJACNP.Add("Graphics Memory", "显存");
		ODPNGBJACNP.Add("Graphics DeviceID", "显卡设备ID");
		ODPNGBJACNP.Add("Graphics Device Vendor", "显卡设备厂商");
		ODPNGBJACNP.Add("Graphics Device Vendor ID", "显卡设备厂商ID");
		ODPNGBJACNP.Add("Device Model", "设备型号");
		ODPNGBJACNP.Add("Device Name", "设备名称");
		ODPNGBJACNP.Add("Device Type", "设备类型");
		ODPNGBJACNP.Add("Device Unique Identifier", "设备唯一标识符");
		ODPNGBJACNP.Add("DPI", "显示器像素密度");
		ODPNGBJACNP.Add("Resolution", "程序分辨率");
		ODPNGBJACNP.Add("Device Resolution", "设备分辨率");
		ODPNGBJACNP.Add("Device Sleep", "设备休眠");
		ODPNGBJACNP.Add("Never Sleep", "永不休眠");
		ODPNGBJACNP.Add("System Setting", "使用系统设置");
		ODPNGBJACNP.Add("Screen Capture", "截屏");
		ODPNGBJACNP.Add("Full Screen", "全屏");
		ODPNGBJACNP.Add("Graphics Quality", "图形质量");
		ODPNGBJACNP.Add("Min FPS", "最低帧率");
		ODPNGBJACNP.Add("Max FPS", "最高帧率");
		ODPNGBJACNP.Add("Lower", "降低质量");
		ODPNGBJACNP.Add("Upgrade", "升高质量");
		ODPNGBJACNP.Add("Very Low", "极低");
		ODPNGBJACNP.Add("Low", "低");
		ODPNGBJACNP.Add("Medium", "中等");
		ODPNGBJACNP.Add("High", "高");
		ODPNGBJACNP.Add("Very High", "极高");
		ODPNGBJACNP.Add("Ultra", "超高");
		ODPNGBJACNP.Add("Current Time", "当前系统时间");
		ODPNGBJACNP.Add("Elapse Time", "已消逝的时间");
		ODPNGBJACNP.Add("Time Scale", "时间缩放倍数");
		ODPNGBJACNP.Add("Multiple", "倍");
		ODPNGBJACNP.Add("Product Name", "项目名称");
		ODPNGBJACNP.Add("Product Identifier", "项目ID");
		ODPNGBJACNP.Add("Product Version", "项目版本");
		ODPNGBJACNP.Add("Product DataPath", "项目数据路径");
		ODPNGBJACNP.Add("Company Name", "公司名称");
		ODPNGBJACNP.Add("Unity Version", "Unity版本");
		ODPNGBJACNP.Add("Has Pro License", "Unity专业版");
		ODPNGBJACNP.Add("True", "是");
		ODPNGBJACNP.Add("False", "否");
		ODPNGBJACNP.Add("NotReachable", "不可到达");
		ODPNGBJACNP.Add("No Network", "没有网络");
		ODPNGBJACNP.Add("WiFi", "移动热点");
		ODPNGBJACNP.Add("Data Network", "数据流量");
		ODPNGBJACNP.Add("Internet State", "网络状态");
		ODPNGBJACNP.Add("Quit", "退出程序");
	}
}
