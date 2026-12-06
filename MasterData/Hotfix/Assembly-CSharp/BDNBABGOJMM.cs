using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using XLuaBase;

public class BDNBABGOJMM
{
	[CompilerGenerated]
	private sealed class KGCNINOGHLM
	{
		public BDNBABGOJMM _003C_003E4__this;

		public Type type;

		public KGCNINOGHLM()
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

		internal int MIGGJJBJFPE(IntPtr L)
		{
			_003C_003E4__this.AMAAGLKOCEL.BMMKCGPJIJK(L, Activator.CreateInstance(type));
			return 1;
		}
	}

	[CompilerGenerated]
	private sealed class CBOMEMHPKBF
	{
		public lua_CSFunction ctor;

		public KGCNINOGHLM CS_0024_003C_003E8__locals1;

		public CBOMEMHPKBF()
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

		internal int IAPECIEAONB(IntPtr L)
		{
			if (HPOICJENMAH.GCMKMKHKMMI(L) == 1)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.BMMKCGPJIJK(L, Activator.CreateInstance(CS_0024_003C_003E8__locals1.type));
				return 1;
			}
			return ctor(L);
		}
	}

	[CompilerGenerated]
	private sealed class BLFKHIIKBBP
	{
		public BDNBABGOJMM _003C_003E4__this;

		public Type type;

		public string eventName;

		public BLFKHIIKBBP()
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

	[CompilerGenerated]
	private sealed class KKOGCFIONFP
	{
		public bool is_static;

		public EventInfo eventInfo;

		public int start_idx;

		public MethodInfo add;

		public MethodInfo remove;

		public BLFKHIIKBBP CS_0024_003C_003E8__locals1;

		internal int BKIEFHDHOFH(IntPtr L)
		{
			object obj = null;
			if (!is_static)
			{
				obj = CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.FFIDBACBGBP(L, 1, CS_0024_003C_003E8__locals1.type);
				if (obj == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #1, needed:" + CS_0024_003C_003E8__locals1.type);
				}
			}
			try
			{
				object obj2 = CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, eventInfo.EventHandlerType, start_idx + 2);
				if (obj2 == null)
				{
					return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #" + (start_idx + 2) + ", needed:" + eventInfo.EventHandlerType);
				}
				string text = HPOICJENMAH.BAHPHLNEHEJ(L, start_idx + 1);
				if (!(text == "+"))
				{
					if (!(text == "-"))
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #" + (start_idx + 1) + ", needed: '+' or '-'" + eventInfo.EventHandlerType);
					}
					if (remove == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, "no remove for event " + CS_0024_003C_003E8__locals1.eventName);
					}
					remove.Invoke(obj, new object[1] { obj2 });
				}
				else
				{
					if (add == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, "no add for event " + CS_0024_003C_003E8__locals1.eventName);
					}
					add.Invoke(obj, new object[1] { obj2 });
				}
			}
			catch (Exception ex)
			{
				return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat(new object[4] { "c# exception:", ex, ",stack:", ex.StackTrace }));
			}
			return 0;
		}

		public KKOGCFIONFP()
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

	private BOBHLFMFMNG AMAAGLKOCEL;

	private PPNCNGDNLPK CBOJDCNKJFI;

	private HNBEBEBABFI LEJEIFEMOAL;

	private Dictionary<Type, lua_CSFunction> JBLMOEOILLN = new Dictionary<Type, lua_CSFunction>();

	private Dictionary<Type, Dictionary<string, lua_CSFunction>> MKJAGEENGPP = new Dictionary<Type, Dictionary<string, lua_CSFunction>>();

	private Dictionary<Type, lua_CSFunction> IOPILJONIPK = new Dictionary<Type, lua_CSFunction>();

	public BDNBABGOJMM(BOBHLFMFMNG AMAAGLKOCEL, PPNCNGDNLPK CBOJDCNKJFI, HNBEBEBABFI LEJEIFEMOAL)
	{
		this.AMAAGLKOCEL = AMAAGLKOCEL;
		this.CBOJDCNKJFI = CBOJDCNKJFI;
		this.LEJEIFEMOAL = LEJEIFEMOAL;
	}

	public lua_CSFunction JJHPJHKDPGF(Type PAPJDGEPNMB, string AOIIMBHJNBI)
	{
		if (!MKJAGEENGPP.ContainsKey(PAPJDGEPNMB))
		{
			MKJAGEENGPP.set_Item(PAPJDGEPNMB, new Dictionary<string, lua_CSFunction>());
		}
		Dictionary<string, lua_CSFunction> dictionary = MKJAGEENGPP.get_Item(PAPJDGEPNMB);
		if (!dictionary.ContainsKey(AOIIMBHJNBI))
		{
			return null;
		}
		return dictionary.get_Item(AOIIMBHJNBI);
	}

	private static bool PKNLCILIPKP(ref MethodBase FGEAAFIPBCE)
	{
		try
		{
			if (!(FGEAAFIPBCE is MethodInfo) || !MHOBKLFLMNE.NPNDCIAPMCK(FGEAAFIPBCE as MethodInfo))
			{
				return false;
			}
			Type[] genericArguments = FGEAAFIPBCE.GetGenericArguments();
			Type[] array = new Type[genericArguments.Length];
			for (int i = 0; i < genericArguments.Length; i++)
			{
				Type[] genericParameterConstraints = genericArguments[i].GetGenericParameterConstraints();
				array[i] = genericParameterConstraints[0];
			}
			FGEAAFIPBCE = ((MethodInfo)FGEAAFIPBCE).MakeGenericMethod(array);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public lua_CSFunction EPELEGFKDOF(Type PAPJDGEPNMB, string AOIIMBHJNBI)
	{
		if (!MKJAGEENGPP.ContainsKey(PAPJDGEPNMB))
		{
			MKJAGEENGPP.set_Item(PAPJDGEPNMB, new Dictionary<string, lua_CSFunction>());
		}
		Dictionary<string, lua_CSFunction> dictionary = MKJAGEENGPP.get_Item(PAPJDGEPNMB);
		if (!dictionary.ContainsKey(AOIIMBHJNBI))
		{
			MemberInfo[] member = PAPJDGEPNMB.GetMember(AOIIMBHJNBI, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
			if (member == null || member.Length == 0 || member[0].MemberType != MemberTypes.Method)
			{
				return null;
			}
			dictionary.set_Item(AOIIMBHJNBI, (lua_CSFunction)BNIIIKELIEM(PAPJDGEPNMB, AOIIMBHJNBI, member).NBEIDALGGAH);
		}
		return dictionary.get_Item(AOIIMBHJNBI);
	}

	public lua_CSFunction HJDHBOBFAKN(Type PAPJDGEPNMB)
	{
		KGCNINOGHLM CS_0024_003C_003E8__locals21 = new KGCNINOGHLM();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.type = PAPJDGEPNMB;
		if (!JBLMOEOILLN.ContainsKey(CS_0024_003C_003E8__locals21.type))
		{
			ConstructorInfo[] constructors = CS_0024_003C_003E8__locals21.type.GetConstructors();
			if (CS_0024_003C_003E8__locals21.type.GBMNLAHHMMH() || constructors == null || constructors.Length == 0)
			{
				if (!IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals21.type))
				{
					return null;
				}
				JBLMOEOILLN.set_Item(CS_0024_003C_003E8__locals21.type, (lua_CSFunction)((IntPtr L) =>
				{
					CS_0024_003C_003E8__locals21._003C_003E4__this.AMAAGLKOCEL.BMMKCGPJIJK(L, Activator.CreateInstance(CS_0024_003C_003E8__locals21.type));
					return 1;
				}));
			}
			else
			{
				CBOMEMHPKBF CS_0024_003C_003E8__locals24 = new CBOMEMHPKBF();
				CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals21;
				CS_0024_003C_003E8__locals24.ctor = BNIIIKELIEM(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type, ".ctor", constructors, OMKLOMIIOJM: true).NBEIDALGGAH;
				if (IELPCHNHIAE.MECLEDEDMPC(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type))
				{
					bool flag = false;
					for (int num = 0; num < constructors.Length; num++)
					{
						if (constructors[num].GetParameters().Length == 0)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						JBLMOEOILLN.set_Item(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type, CS_0024_003C_003E8__locals24.ctor);
					}
					else
					{
						JBLMOEOILLN.set_Item(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type, (lua_CSFunction)((IntPtr L) =>
						{
							if (HPOICJENMAH.GCMKMKHKMMI(L) == 1)
							{
								CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.BMMKCGPJIJK(L, Activator.CreateInstance(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type));
								return 1;
							}
							return CS_0024_003C_003E8__locals24.ctor(L);
						}));
					}
				}
				else
				{
					JBLMOEOILLN.set_Item(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.type, CS_0024_003C_003E8__locals24.ctor);
				}
			}
		}
		return JBLMOEOILLN.get_Item(CS_0024_003C_003E8__locals21.type);
	}

	public lua_CSFunction NDEDNEKIJPI(Type PAPJDGEPNMB)
	{
		if (!typeof(Delegate).IsAssignableFrom(PAPJDGEPNMB))
		{
			return null;
		}
		if (!IOPILJONIPK.ContainsKey(PAPJDGEPNMB))
		{
			IOPILJONIPK.set_Item(PAPJDGEPNMB, (lua_CSFunction)BNIIIKELIEM(PAPJDGEPNMB, PAPJDGEPNMB.ToString(), new MethodBase[1] { PAPJDGEPNMB.GetMethod("Invoke") }).NBEIDALGGAH);
		}
		return IOPILJONIPK.get_Item(PAPJDGEPNMB);
	}

	public lua_CSFunction LLMCECKANKA(Type PAPJDGEPNMB, string DINDLIEBJGP)
	{
		BLFKHIIKBBP bLFKHIIKBBP = new BLFKHIIKBBP();
		bLFKHIIKBBP._003C_003E4__this = this;
		bLFKHIIKBBP.type = PAPJDGEPNMB;
		bLFKHIIKBBP.eventName = DINDLIEBJGP;
		if (!MKJAGEENGPP.ContainsKey(bLFKHIIKBBP.type))
		{
			MKJAGEENGPP.set_Item(bLFKHIIKBBP.type, new Dictionary<string, lua_CSFunction>());
		}
		Dictionary<string, lua_CSFunction> dictionary = MKJAGEENGPP.get_Item(bLFKHIIKBBP.type);
		if (!dictionary.ContainsKey(bLFKHIIKBBP.eventName))
		{
			KKOGCFIONFP CS_0024_003C_003E8__locals41 = new KKOGCFIONFP();
			CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1 = bLFKHIIKBBP;
			CS_0024_003C_003E8__locals41.eventInfo = CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.type.GetEvent(CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (CS_0024_003C_003E8__locals41.eventInfo == null)
			{
				throw new Exception(CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.type.Name + " has no event named: " + CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName);
			}
			CS_0024_003C_003E8__locals41.start_idx = 0;
			CS_0024_003C_003E8__locals41.add = CS_0024_003C_003E8__locals41.eventInfo.GetAddMethod(nonPublic: true);
			CS_0024_003C_003E8__locals41.remove = CS_0024_003C_003E8__locals41.eventInfo.GetRemoveMethod(nonPublic: true);
			if (CS_0024_003C_003E8__locals41.add == null && CS_0024_003C_003E8__locals41.remove == null)
			{
				throw new Exception(CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.type.Name + "'s " + CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName + " has either add nor remove");
			}
			CS_0024_003C_003E8__locals41.is_static = ((CS_0024_003C_003E8__locals41.add != null) ? CS_0024_003C_003E8__locals41.add.IsStatic : CS_0024_003C_003E8__locals41.remove.IsStatic);
			if (!CS_0024_003C_003E8__locals41.is_static)
			{
				CS_0024_003C_003E8__locals41.start_idx = 1;
			}
			dictionary.set_Item(CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName, (lua_CSFunction)((IntPtr L) =>
			{
				object obj = null;
				if (!CS_0024_003C_003E8__locals41.is_static)
				{
					obj = CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.FFIDBACBGBP(L, 1, CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.type);
					if (obj == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #1, needed:" + CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.type);
					}
				}
				try
				{
					object obj2 = CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1._003C_003E4__this.AMAAGLKOCEL.LPGJGKLLMMH(L, CS_0024_003C_003E8__locals41.eventInfo.EventHandlerType, CS_0024_003C_003E8__locals41.start_idx + 2);
					if (obj2 == null)
					{
						return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #" + (CS_0024_003C_003E8__locals41.start_idx + 2) + ", needed:" + CS_0024_003C_003E8__locals41.eventInfo.EventHandlerType);
					}
					string text = HPOICJENMAH.BAHPHLNEHEJ(L, CS_0024_003C_003E8__locals41.start_idx + 1);
					if (!(text == "+"))
					{
						if (!(text == "-"))
						{
							return HPOICJENMAH.DOCFKMDDCJI(L, "invalid #" + (CS_0024_003C_003E8__locals41.start_idx + 1) + ", needed: '+' or '-'" + CS_0024_003C_003E8__locals41.eventInfo.EventHandlerType);
						}
						if (CS_0024_003C_003E8__locals41.remove == null)
						{
							return HPOICJENMAH.DOCFKMDDCJI(L, "no remove for event " + CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName);
						}
						CS_0024_003C_003E8__locals41.remove.Invoke(obj, new object[1] { obj2 });
					}
					else
					{
						if (CS_0024_003C_003E8__locals41.add == null)
						{
							return HPOICJENMAH.DOCFKMDDCJI(L, "no add for event " + CS_0024_003C_003E8__locals41.CS_0024_003C_003E8__locals1.eventName);
						}
						CS_0024_003C_003E8__locals41.add.Invoke(obj, new object[1] { obj2 });
					}
				}
				catch (Exception ex)
				{
					return HPOICJENMAH.DOCFKMDDCJI(L, string.Concat(new object[4] { "c# exception:", ex, ",stack:", ex.StackTrace }));
				}
				return 0;
			}));
		}
		return dictionary.get_Item(bLFKHIIKBBP.eventName);
	}

	public CHGOCLFKCKF BNIIIKELIEM(Type PAPJDGEPNMB, string AOIIMBHJNBI, IEnumerable<MemberInfo> CCKKOODOPGE, bool OMKLOMIIOJM = false)
	{
		_ = PAPJDGEPNMB == typeof(NCNLJOAEJGK);
		List<ANIDPMKMELE> list = null;
		object obj = null;
		foreach (MemberInfo item in CCKKOODOPGE)
		{
			MethodBase FGEAAFIPBCE = item as MethodBase;
			if (FGEAAFIPBCE == null || (FGEAAFIPBCE.IsGenericMethodDefinition && !PKNLCILIPKP(ref FGEAAFIPBCE)))
			{
				continue;
			}
			ANIDPMKMELE aNIDPMKMELE = new ANIDPMKMELE(AMAAGLKOCEL, PAPJDGEPNMB, FGEAAFIPBCE);
			aNIDPMKMELE.LPGHBBNLIFA(CBOJDCNKJFI, LEJEIFEMOAL);
			if (obj == null)
			{
				obj = aNIDPMKMELE;
				continue;
			}
			if (list == null)
			{
				list = new List<ANIDPMKMELE>();
				list.Add((ANIDPMKMELE)obj);
				obj = list;
			}
			list.Add(aNIDPMKMELE);
		}
		return new CHGOCLFKCKF(AOIIMBHJNBI, obj, OMKLOMIIOJM);
	}
}
