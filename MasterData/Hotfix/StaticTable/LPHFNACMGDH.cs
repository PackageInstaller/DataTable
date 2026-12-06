using System;
using System.IO;
using Google.Protobuf;

public class LPHFNACMGDH
{
	private static readonly byte[] FMLHFFIPGNN = new byte[4];

	private static string BIKDJKIOFEF;

	private static bool NKFKKJPHFIP = false;

	private static Func<string, string> PEBEFNACFGC;

	private static string GFFIFPBJFOC;

	private static void HCNACLAIJAB<TW, T>(string LJOKKHADJFE, out StcTableDataMap<T> PGBOJOIBNEE) where TW : global::LINLNMOMNGG<T>, IMessage<TW>, new() where T : FNJFJGIKAEC, IMessage<T>
	{
		if (!File.Exists(LJOKKHADJFE))
		{
			throw new FileNotFoundException($"未找到目标二进制文件:{LJOKKHADJFE}");
		}
		Stream stream = File.OpenRead(LJOKKHADJFE);
		int num;
		lock (FMLHFFIPGNN)
		{
			stream.Read(FMLHFFIPGNN, 0, FMLHFFIPGNN.Length);
			num = (int)BitConverter.ToUInt32(FMLHFFIPGNN, 0);
		}
		BPFEHBLMNJH bPFEHBLMNJH = null;
		long position = 0L;
		try
		{
			byte[] array = KIDNOABHEMP.GIMLDILFAEN(num);
			position = stream.Position;
			stream.Read(array, 0, num);
			bPFEHBLMNJH = BPFEHBLMNJH.IDHIIDONIOL.ParseFrom(array, 0, num);
		}
		catch (Exception arg)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"目标二进制文件:{LJOKKHADJFE},解析出现异常，已做容错处理：{arg}");
			byte[] array = new byte[num];
			stream.Position = position;
			stream.Read(array, 0, num);
			MessageParser<BPFEHBLMNJH> messageParser = new MessageParser<BPFEHBLMNJH>(() =>
			{
				if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: Read out of bounds.*/;
			});
			try
			{
				bPFEHBLMNJH = messageParser.ParseFrom(array, 0, num);
			}
			catch (Exception)
			{
				NKPCJIMOOLG.HCACLDKOOCC("目标二进制文件:" + LJOKKHADJFE + ",已经彻底解析寄了，无法容错");
				stream.Close();
				throw;
			}
		}
		finally
		{
			KIDNOABHEMP.HLEAPPGNLJL();
		}
		try
		{
			uint num2 = (uint)(num + FMLHFFIPGNN.Length);
			global::LAKDCOPGGBL<TW, T> loader = new global::LAKDCOPGGBL<TW, T>(bPFEHBLMNJH, num2, stream);
			PGBOJOIBNEE = new StcTableDataMap<T>(loader, bPFEHBLMNJH.LCICHOOBALJ);
			if (typeof(T).GetInterface("IForceClearTableData") != null)
			{
				LKPKEOCIFAI.KBLALKIGNND(PGBOJOIBNEE);
			}
			if (NKFKKJPHFIP)
			{
				PGBOJOIBNEE.ForcePreLoadAll();
			}
		}
		catch (Exception)
		{
			stream.Close();
			throw;
		}
	}

	public static void LPCKEHFOHOP(Func<string, string> GLOMABFJPLO)
	{
		PEBEFNACFGC = GLOMABFJPLO;
	}

	public static void OOJIKNBAODI(string LJOKKHADJFE)
	{
		GFFIFPBJFOC = LJOKKHADJFE;
	}

	public static void AMFNHGBDHJH<TW, T>(out StcTableDataMap<T> PGBOJOIBNEE, string OICLNGFHCKK) where TW : global::LINLNMOMNGG<T>, IMessage<TW>, new() where T : FNJFJGIKAEC, IMessage<T>
	{
		try
		{
			PGBOJOIBNEE = null;
			string lJOKKHADJFE;
			if (!string.IsNullOrEmpty(GFFIFPBJFOC))
			{
				string text = Path.Combine(Path.Combine(BIKDJKIOFEF, GFFIFPBJFOC), OICLNGFHCKK + ".bytes");
				lJOKKHADJFE = ((!File.Exists(text)) ? Path.Combine(BIKDJKIOFEF, OICLNGFHCKK + ".bytes") : text);
			}
			else
			{
				lJOKKHADJFE = Path.Combine(BIKDJKIOFEF, OICLNGFHCKK + ".bytes");
			}
			HCNACLAIJAB<TW, T>(lJOKKHADJFE, out PGBOJOIBNEE);
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"加载表格{OICLNGFHCKK},失败！！！{ex.ToString()}");
			throw;
		}
	}

	public static void DOKFPOFDHCF(string LJOKKHADJFE)
	{
		if (PEBEFNACFGC != null)
		{
			LJOKKHADJFE = PEBEFNACFGC(LJOKKHADJFE);
		}
		BIKDJKIOFEF = LJOKKHADJFE;
	}

	public static void KCPMLKCBILF(bool FMDHHEJLPML)
	{
		NKFKKJPHFIP = FMDHHEJLPML;
	}
}
