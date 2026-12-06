using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using XLua;
using XLuaBase;

public class APNHOPGJGHN : IDisposable
{
	internal struct CFOKANEPLEH
	{
		public int IJICLDFPBKN;

		public bool GAEDCLMKDGC;
	}

	public delegate byte[] JPCMFKCJLAO(ref string KFOGJENMMGB);

	public const string GIBOKMOEGNF = "xlua_csharp_namespace";

	public const string JLKBHOIOICL = "xlua_main_thread";

	internal IntPtr EICLLCNPHGD;

	private LACJHPEEBJD HDDPGGMLIDE;

	internal BOBHLFMFMNG AMAAGLKOCEL;

	internal int FFAIJAMPGEE = -1;

	internal object JABJOCIBNIB = new object();

	private const int CIADHLEGNGJ = 105;

	private static List<Action<APNHOPGJGHN, BOBHLFMFMNG>> DIPGEJBFJPB;

	private int IFIHKNOGKOK;

	private int BDLPGPDBEIK = 20;

	private Func<object, bool> DCDONCKHLPI = NALGDLLOJAD;

	private bool GEINPHBFHEO;

	public static Func<string, string> OAOJOOILCAP;

	private Queue<CFOKANEPLEH> BCHFJJHMKGE = new Queue<CFOKANEPLEH>();

	private string EFEOCLOLCEN = " \r\n            local metatable = {}\r\n            local rawget = rawget\r\n            local setmetatable = setmetatable\r\n            local import_type = xlua.import_type\r\n            local import_generic_type = xlua.import_generic_type\r\n            local load_assembly = xlua.load_assembly\r\n\r\n            function metatable:__index(key) \r\n                local fqn = rawget(self,'.fqn')\r\n                fqn = ((fqn and fqn .. '.') or '') .. key\r\n\r\n                local obj = import_type(fqn)\r\n\r\n                if obj == nil then\r\n                    -- It might be an assembly, so we load it too.\r\n                    obj = { ['.fqn'] = fqn }\r\n                    setmetatable(obj, metatable)\r\n                elseif obj == true then\r\n                    return rawget(self, key)\r\n                end\r\n\r\n                -- Cache this lookup\r\n                rawset(self, key, obj)\r\n                return obj\r\n            end\r\n\r\n            function metatable:__newindex()\r\n                error('No such type: ' .. rawget(self,'.fqn'), 2)\r\n            end\r\n\r\n            -- A non-type has been called; e.g. foo = System.Foo()\r\n            function metatable:__call(...)\r\n                local n = select('#', ...)\r\n                local fqn = rawget(self,'.fqn')\r\n                if n > 0 then\r\n                    local gt = import_generic_type(fqn, ...)\r\n                    if gt then\r\n                        return rawget(CS, gt)\r\n                    end\r\n                end\r\n                error('No such type: ' .. fqn, 2)\r\n            end\r\n\r\n            CS = CS or {}\r\n            setmetatable(CS, metatable)\r\n\r\n            typeof = function(t) return t.UnderlyingSystemType end\r\n            cast = xlua.cast\r\n            if not setfenv or not getfenv then\r\n                local function getfunction(level)\r\n                    local info = debug.getinfo(level + 1, 'f')\r\n                    return info and info.func\r\n                end\r\n\r\n                function setfenv(fn, env)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      debug.upvaluejoin(fn, i, (function()\r\n                        return env\r\n                      end), 1)\r\n                      break\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n\r\n                    i = i + 1\r\n                  end\r\n\r\n                  return fn\r\n                end\r\n\r\n                function getfenv(fn)\r\n                  if type(fn) == 'number' then fn = getfunction(fn + 1) end\r\n                  local i = 1\r\n                  while true do\r\n                    local name, val = debug.getupvalue(fn, i)\r\n                    if name == '_ENV' then\r\n                      return val\r\n                    elseif not name then\r\n                      break\r\n                    end\r\n                    i = i + 1\r\n                  end\r\n                end\r\n            end\r\n\r\n            xlua.hotfix = function(cs, field, func)\r\n                if func == nil then func = false end\r\n                local tbl = (type(field) == 'table') and field or {[field] = func}\r\n                for k, v in pairs(tbl) do\r\n                    local cflag = ''\r\n                    if k == '.ctor' then\r\n                        cflag = '_c'\r\n                        k = 'ctor'\r\n                    end\r\n                    local f = type(v) == 'function' and v or nil\r\n                    xlua.access(cs, cflag .. '__Hotfix0_'..k, f) -- at least one\r\n                    pcall(function()\r\n                        for i = 1, 99 do\r\n                            xlua.access(cs, cflag .. '__Hotfix'..i..'_'..k, f)\r\n                        end\r\n                    end)\r\n                end\r\n                xlua.private_accessible(cs)\r\n            end\r\n            xlua.getmetatable = function(cs)\r\n                return xlua.metatable_operation(cs)\r\n            end\r\n            xlua.setmetatable = function(cs, mt)\r\n                return xlua.metatable_operation(cs, mt)\r\n            end\r\n            xlua.setclass = function(parent, name, impl)\r\n                impl.UnderlyingSystemType = parent[name].UnderlyingSystemType\r\n                rawset(parent, name, impl)\r\n            end\r\n            \r\n            local base_mt = {\r\n                __index = function(t, k)\r\n                    local csobj = t['__csobj']\r\n                    local func = csobj['<>xLuaBaseProxy_'..k]\r\n                    return function(_, ...)\r\n                         return func(csobj, ...)\r\n                    end\r\n                end\r\n            }\r\n            base = function(csobj)\r\n                return setmetatable({__csobj = csobj}, base_mt)\r\n            end\r\n            ";

	internal List<JPCMFKCJLAO> DFNKIIEIEJN = new List<JPCMFKCJLAO>();

	internal Dictionary<string, lua_CSFunction> OPLNLHBBJCA = new Dictionary<string, lua_CSFunction>();

	internal IntPtr KAMIBMCMPJA
	{
		get
		{
			if (EICLLCNPHGD == IntPtr.Zero)
			{
				throw new InvalidOperationException("this lua env had disposed!");
			}
			return EICLLCNPHGD;
		}
	}

	internal object PNPPKOFIMHE => JABJOCIBNIB;

	public LACJHPEEBJD KOIIOBGODOE => HDDPGGMLIDE;

	public int KCIBPHIKMJB
	{
		get
		{
			lock (PNPPKOFIMHE)
			{
				int num = HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETPAUSE, 200);
				HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETPAUSE, num);
				return num;
			}
		}
		set
		{
			lock (PNPPKOFIMHE)
			{
				HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETPAUSE, value);
			}
		}
	}

	public int IBPBHHDHOEJ
	{
		get
		{
			lock (PNPPKOFIMHE)
			{
				int num = HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETSTEPMUL, 200);
				HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETSTEPMUL, num);
				return num;
			}
		}
		set
		{
			lock (PNPPKOFIMHE)
			{
				HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSETSTEPMUL, value);
			}
		}
	}

	public int IHMAIMFFKJD
	{
		get
		{
			lock (PNPPKOFIMHE)
			{
				return HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCCOUNT, 0);
			}
		}
	}

	public void KMJBIHBMPOD(int JAGKPAKOBMO)
	{
		lock (PNPPKOFIMHE)
		{
			object obj = AMAAGLKOCEL.FFIDBACBGBP(KAMIBMCMPJA, -1);
			HPOICJENMAH.OEIKCAOKJNI(KAMIBMCMPJA, JAGKPAKOBMO);
			if (obj is Exception ex)
			{
				throw ex;
			}
			if (obj == null)
			{
				obj = "Unknown Lua Error";
			}
			string text = obj.ToString();
			if (OAOJOOILCAP != null)
			{
				text = OAOJOOILCAP(text);
			}
			throw new LuaException(text);
		}
	}

	private static bool NALGDLLOJAD(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is UnityEngine.Object)
		{
			return BPNAMLNEDMJ as UnityEngine.Object != null;
		}
		return true;
	}

	public void OKLKJLAPMGP()
	{
		lock (PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KAMIBMCMPJA;
			lock (BCHFJJHMKGE)
			{
				while (BCHFJJHMKGE.Count > 0)
				{
					CFOKANEPLEH cFOKANEPLEH = BCHFJJHMKGE.Dequeue();
					AMAAGLKOCEL.AACMDEJIFGM(kAMIBMCMPJA, cFOKANEPLEH.IJICLDFPBKN, cFOKANEPLEH.GAEDCLMKDGC);
				}
			}
			IFIHKNOGKOK = AMAAGLKOCEL.IIMDABNHAKL.BKOOEELFODE(IFIHKNOGKOK, BDLPGPDBEIK, DCDONCKHLPI, AMAAGLKOCEL.CLHOCGNPIEJ);
		}
	}

	private void PHNIKHGILIC(lua_CSFunction DAPMJFODNKD, int JFDBEBMJNEE)
	{
		lock (PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KAMIBMCMPJA;
			HPOICJENMAH.FMNMEHIIJME(kAMIBMCMPJA);
			if (!HPOICJENMAH.ONKCLEDLDDM(kAMIBMCMPJA, -1))
			{
				throw new Exception("Can not set searcher!");
			}
			uint num = HPOICJENMAH.LEKDJFJMFLJ(kAMIBMCMPJA, -1);
			JFDBEBMJNEE = (int)((JFDBEBMJNEE < 0) ? (num + JFDBEBMJNEE + 2) : JFDBEBMJNEE);
			for (int num2 = (int)(num + 1); num2 > JFDBEBMJNEE; num2--)
			{
				HPOICJENMAH.ABLCLDHKKFF(kAMIBMCMPJA, -1, num2 - 1);
				HPOICJENMAH.CCIJDFPPPOC(kAMIBMCMPJA, -2, num2);
			}
			HPOICJENMAH.KAEICPKFOHJ(kAMIBMCMPJA, DAPMJFODNKD);
			HPOICJENMAH.CCIJDFPPPOC(kAMIBMCMPJA, -2, JFDBEBMJNEE);
			HPOICJENMAH.FAAKKCPBKGO(kAMIBMCMPJA, 1);
		}
	}

	public void JNNFFBFNFGJ(JPCMFKCJLAO PKIDNMFEDKI)
	{
		DFNKIIEIEJN.Add(PKIDNMFEDKI);
	}

	public virtual void FKBEHNIDJED(bool JPIHBGEJINI)
	{
		lock (PNPPKOFIMHE)
		{
			if (!GEINPHBFHEO)
			{
				OKLKJLAPMGP();
				if (!AMAAGLKOCEL.LJGJHEPEIML())
				{
					Debug.LogError("try to dispose a LuaEnv with C# callback!");
				}
				OJGKPBGMKKC.IMEHFOJFKKB.BPHECINOEEH(KAMIBMCMPJA);
				HPOICJENMAH.PPJACFKFBJP(KAMIBMCMPJA);
				AMAAGLKOCEL = null;
				EICLLCNPHGD = IntPtr.Zero;
				GEINPHBFHEO = true;
			}
		}
	}

	public void CPKNFEHLEAI()
	{
		lock (PNPPKOFIMHE)
		{
			HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSTOP, 0);
		}
	}

	public LACJHPEEBJD OKIIEEJGHAH()
	{
		lock (PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KAMIBMCMPJA;
			int kOGPPAADLEM = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			HPOICJENMAH.AICFGEODFIP(kAMIBMCMPJA);
			LACJHPEEBJD result = (LACJHPEEBJD)AMAAGLKOCEL.FFIDBACBGBP(kAMIBMCMPJA, -1, typeof(LACJHPEEBJD));
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, kOGPPAADLEM);
			return result;
		}
	}

	public APNHOPGJGHN()
	{
		if (HPOICJENMAH.JIKOGEAHGNF() != 105)
		{
			throw new InvalidProgramException("wrong lib version expect:" + 105 + " but got:" + HPOICJENMAH.JIKOGEAHGNF());
		}
		lock (PNPPKOFIMHE)
		{
			LFKFJEIGKDG.MFGJCEJJJIE = HPOICJENMAH.BJCKOALCKMD();
			EICLLCNPHGD = HPOICJENMAH.CECNHIKEHMN();
			HPOICJENMAH.GJHGMELKFPH(EICLLCNPHGD);
			HPOICJENMAH.DHBDALHKNJP(EICLLCNPHGD);
			AMAAGLKOCEL = new BOBHLFMFMNG(this, EICLLCNPHGD);
			AMAAGLKOCEL.GBPHGDLCCNB(EICLLCNPHGD);
			AMAAGLKOCEL.PANOHGFDBLG(EICLLCNPHGD);
			OJGKPBGMKKC.IMEHFOJFKKB.LDLOOKIHCMO(EICLLCNPHGD, AMAAGLKOCEL);
			HPOICJENMAH.OPLENAFCBFD(EICLLCNPHGD, DPCHNIGGHFE.PCIDBHMHJEC);
			HPOICJENMAH.KAEICPKFOHJ(EICLLCNPHGD, DPCHNIGGHFE.FNJIODEEJME);
			if (HPOICJENMAH.DPBAJGADFBA(EICLLCNPHGD, "print") != 0)
			{
				throw new Exception("call xlua_setglobal fail!");
			}
			PNINHDENKCL.PANOHGFDBLG(EICLLCNPHGD);
			PHNIKHGILIC(DPCHNIGGHFE.DDGLNKHKPDO, 2);
			PHNIKHGILIC(DPCHNIGGHFE.BKILAEEHLHF, 3);
			PHNIKHGILIC(DPCHNIGGHFE.EDGGDGHGDAJ, 4);
			PHNIKHGILIC(DPCHNIGGHFE.NJBEEAENNOK, -1);
			AELMLAMOPKM(EFEOCLOLCEN, "Init");
			EFEOCLOLCEN = null;
			BHNIJAPFKJJ("socket.core", DPCHNIGGHFE.JKAFHOAICCK);
			BHNIJAPFKJJ("socket", DPCHNIGGHFE.JKAFHOAICCK);
			BHNIJAPFKJJ("CS", DPCHNIGGHFE.DPGBDPEEBGL);
			HPOICJENMAH.AICFGEODFIP(EICLLCNPHGD);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "__index");
			HPOICJENMAH.KAEICPKFOHJ(EICLLCNPHGD, DPCHNIGGHFE.EOJEKPFBIDI);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, -3);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "LuaIndexs");
			HPOICJENMAH.AICFGEODFIP(EICLLCNPHGD);
			HPOICJENMAH.PEDBEACJGMG(EICLLCNPHGD, -3);
			HPOICJENMAH.GLPHBFIGBHJ(EICLLCNPHGD, -2);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "LuaNewIndexs");
			HPOICJENMAH.AICFGEODFIP(EICLLCNPHGD);
			HPOICJENMAH.PEDBEACJGMG(EICLLCNPHGD, -3);
			HPOICJENMAH.GLPHBFIGBHJ(EICLLCNPHGD, -2);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "LuaClassIndexs");
			HPOICJENMAH.AICFGEODFIP(EICLLCNPHGD);
			HPOICJENMAH.PEDBEACJGMG(EICLLCNPHGD, -3);
			HPOICJENMAH.GLPHBFIGBHJ(EICLLCNPHGD, -2);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "LuaClassNewIndexs");
			HPOICJENMAH.AICFGEODFIP(EICLLCNPHGD);
			HPOICJENMAH.PEDBEACJGMG(EICLLCNPHGD, -3);
			HPOICJENMAH.GLPHBFIGBHJ(EICLLCNPHGD, -2);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.FAAKKCPBKGO(EICLLCNPHGD, 1);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "xlua_main_thread");
			HPOICJENMAH.LFDCJMGEKHM(EICLLCNPHGD);
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			HPOICJENMAH.AMACIIDCECI(EICLLCNPHGD, "xlua_csharp_namespace");
			if (HPOICJENMAH.MCNJDBMHNMD(EICLLCNPHGD, "CS") != 0)
			{
				throw new Exception("get CS fail!");
			}
			HPOICJENMAH.JLPABFBCPNM(EICLLCNPHGD, LFKFJEIGKDG.MFGJCEJJJIE);
			AMAAGLKOCEL.PLJMEOIEJLM(typeof(Type), "System.MonoType");
			if (HPOICJENMAH.MCNJDBMHNMD(EICLLCNPHGD, "_G") != 0)
			{
				throw new Exception("get _G fail!");
			}
			AMAAGLKOCEL.GMBACJEEACH(EICLLCNPHGD, -1, out HDDPGGMLIDE);
			HPOICJENMAH.FAAKKCPBKGO(EICLLCNPHGD, 1);
			FFAIJAMPGEE = HPOICJENMAH.IIIMPJNFFKH(EICLLCNPHGD);
			if (DIPGEJBFJPB != null)
			{
				for (int i = 0; i < DIPGEJBFJPB.Count; i++)
				{
					DIPGEJBFJPB.get_Item(i)(this, AMAAGLKOCEL);
				}
			}
			AMAAGLKOCEL.HAGPHECIEAC(EICLLCNPHGD);
			AMAAGLKOCEL.FDMIPCOJMAL(EICLLCNPHGD);
			AMAAGLKOCEL.JLJMAIJCJFD(EICLLCNPHGD);
		}
	}

	public void MEJADHNFLHK()
	{
		lock (PNPPKOFIMHE)
		{
			HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCRESTART, 0);
		}
	}

	public void PLJMEOIEJLM(Type PAPJDGEPNMB, string MBIJMFNDGJF)
	{
		AMAAGLKOCEL.PLJMEOIEJLM(PAPJDGEPNMB, MBIJMFNDGJF);
	}

	public T FDLHPEBPOCN<T>(byte[] NMEDPJGNNGC, string OADKILPJBKK = "chunk", LACJHPEEBJD GDKMOCDCIAP = null)
	{
		lock (PNPPKOFIMHE)
		{
			if (typeof(T) != typeof(HEMOFEBKPBA) && !typeof(T).IsSubclassOf(typeof(Delegate)))
			{
				throw new InvalidOperationException(typeof(T).Name + " is not a delegate type nor LuaFunction");
			}
			IntPtr kAMIBMCMPJA = KAMIBMCMPJA;
			int num = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			if (HPOICJENMAH.DCADMICOHEI(kAMIBMCMPJA, NMEDPJGNNGC, NMEDPJGNNGC.Length, OADKILPJBKK) != 0)
			{
				KMJBIHBMPOD(num);
			}
			if (GDKMOCDCIAP != null)
			{
				GDKMOCDCIAP.OIAODKAJCGJ(kAMIBMCMPJA);
				HPOICJENMAH.FEOFMDIKLIG(kAMIBMCMPJA, -2);
			}
			T result = (T)AMAAGLKOCEL.FFIDBACBGBP(kAMIBMCMPJA, -1, typeof(T));
			HPOICJENMAH.OEIKCAOKJNI(kAMIBMCMPJA, num);
			return result;
		}
	}

	public T FDLHPEBPOCN<T>(string NMEDPJGNNGC, string OADKILPJBKK = "chunk", LACJHPEEBJD GDKMOCDCIAP = null)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(NMEDPJGNNGC);
		return FDLHPEBPOCN<T>(bytes, OADKILPJBKK, GDKMOCDCIAP);
	}

	public static void JBLOKDMIOEC(Action<APNHOPGJGHN, BOBHLFMFMNG> HPLICAOBDFK)
	{
		if (DIPGEJBFJPB == null)
		{
			DIPGEJBFJPB = new List<Action<APNHOPGJGHN, BOBHLFMFMNG>>();
		}
		DIPGEJBFJPB.Add(HPLICAOBDFK);
	}

	public object[] AELMLAMOPKM(string NMEDPJGNNGC, string OADKILPJBKK = "chunk", LACJHPEEBJD GDKMOCDCIAP = null)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(NMEDPJGNNGC);
		return AELMLAMOPKM(bytes, OADKILPJBKK, GDKMOCDCIAP);
	}

	public object[] AELMLAMOPKM(byte[] NMEDPJGNNGC, string OADKILPJBKK = "chunk", LACJHPEEBJD GDKMOCDCIAP = null)
	{
		lock (PNPPKOFIMHE)
		{
			IntPtr kAMIBMCMPJA = KAMIBMCMPJA;
			int jAGKPAKOBMO = HPOICJENMAH.GCMKMKHKMMI(kAMIBMCMPJA);
			int num = HPOICJENMAH.CENJEGCFMPN(kAMIBMCMPJA, FFAIJAMPGEE);
			if (HPOICJENMAH.DCADMICOHEI(kAMIBMCMPJA, NMEDPJGNNGC, NMEDPJGNNGC.Length, OADKILPJBKK) == 0)
			{
				if (GDKMOCDCIAP != null)
				{
					GDKMOCDCIAP.OIAODKAJCGJ(kAMIBMCMPJA);
					HPOICJENMAH.FEOFMDIKLIG(kAMIBMCMPJA, -2);
				}
				if (HPOICJENMAH.EEBHKGOBCGB(kAMIBMCMPJA, 0, -1, num) == 0)
				{
					HPOICJENMAH.AJMLLMIMEOO(kAMIBMCMPJA, num);
					return AMAAGLKOCEL.KBOAKFDLEHH(kAMIBMCMPJA, jAGKPAKOBMO);
				}
				KMJBIHBMPOD(jAGKPAKOBMO);
			}
			else
			{
				KMJBIHBMPOD(jAGKPAKOBMO);
			}
			return null;
		}
	}

	public bool GKPJCMFJFMB(int DMLAAAJAFLL)
	{
		lock (PNPPKOFIMHE)
		{
			return HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCSTEP, DMLAAAJAFLL) != 0;
		}
	}

	internal void BMHJNFCJFGM(CFOKANEPLEH EKKHGACDHMG)
	{
		lock (BCHFJJHMKGE)
		{
			BCHFJJHMKGE.Enqueue(EKKHGACDHMG);
		}
	}

	public void NHCPDNCABEI()
	{
		lock (PNPPKOFIMHE)
		{
			HPOICJENMAH.HBDNEKBGAHI(KAMIBMCMPJA, KJIFNBMDGOK.LUA_GCCOLLECT, 0);
		}
	}

	public void BHNIJAPFKJJ(string LOFOELMBDBM, lua_CSFunction HPLICAOBDFK)
	{
		if (!MHOBKLFLMNE.LCMDOLNLFIF(HPLICAOBDFK))
		{
			throw new Exception("initer must be static and has MonoPInvokeCallback Attribute!");
		}
		OPLNLHBBJCA.Add(LOFOELMBDBM, HPLICAOBDFK);
	}

	public void Dispose()
	{
		NHCPDNCABEI();
		GC.Collect();
		GC.WaitForPendingFinalizers();
		FKBEHNIDJED(JPIHBGEJINI: true);
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	public HEMOFEBKPBA FDLHPEBPOCN(string NMEDPJGNNGC, string OADKILPJBKK = "chunk", LACJHPEEBJD GDKMOCDCIAP = null)
	{
		return FDLHPEBPOCN<HEMOFEBKPBA>(NMEDPJGNNGC, OADKILPJBKK, GDKMOCDCIAP);
	}

	public void CHGHKKDPEEG()
	{
		OKLKJLAPMGP();
	}
}
