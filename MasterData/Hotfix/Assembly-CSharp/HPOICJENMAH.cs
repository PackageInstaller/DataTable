using System;
using System.Runtime.InteropServices;
using System.Text;
using XLuaBase;

public class HPOICJENMAH
{
	public static bool LHPDOFOJPOO(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out short JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_int16_t(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static void MFJELFGGMMA(IntPtr KAMIBMCMPJA, uint HCEOCACFNHG, int NHMONHMDPEK)
	{
		Lua.xlua_pushcstable(KAMIBMCMPJA, HCEOCACFNHG, NHMONHMDPEK);
	}

	public static int MCNJDBMHNMD(IntPtr KAMIBMCMPJA, string LOFOELMBDBM)
	{
		return Lua.xlua_getglobal(KAMIBMCMPJA, LOFOELMBDBM);
	}

	public static string BAHPHLNEHEJ(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_tostring(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void AEKBGBEMMFA(IntPtr KAMIBMCMPJA, int JJHIEGJDPCP, int NHMONHMDPEK, bool HHCABGLKEBK, int BBHFKIIOPHN)
	{
		Lua.xlua_pushcsobj(KAMIBMCMPJA, JJHIEGJDPCP, NHMONHMDPEK, HHCABGLKEBK, BBHFKIIOPHN);
	}

	public static IntPtr NIBAGBJJMBM(IntPtr KAMIBMCMPJA, int DBNGDLPEPOA, int OHGNCLJIIIE)
	{
		return Lua.lua_getupvalue(KAMIBMCMPJA, DBNGDLPEPOA, OHGNCLJIIIE);
	}

	public static int DPBAJGADFBA(IntPtr KAMIBMCMPJA, string LOFOELMBDBM)
	{
		return Lua.xlua_setglobal(KAMIBMCMPJA, LOFOELMBDBM);
	}

	public static bool HBCBLHFLKHL(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_isinteger(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static bool BEMPFFNKMLG(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, short JGKAHBPHPFO)
	{
		return Lua.xlua_pack_int16_t(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static bool EMKJABNFIED(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, ref decimal CGALDEHFCFK)
	{
		return Lua.xlua_pack_decimal(OCHPJOOGPJG, MKEMAJFGGCH, ref CGALDEHFCFK);
	}

	public static IntPtr INEAPHMNMNM()
	{
		return Lua.xlua_tag();
	}

	public static bool NPLIKCECMCM(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float BJGCALDJPOF, float BNCJJFALEKK)
	{
		return Lua.xlua_pack_float2(OCHPJOOGPJG, MKEMAJFGGCH, BJGCALDJPOF, BNCJJFALEKK);
	}

	public static int JKOLGKLPIDM(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.xlua_tointeger(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static bool BKBAJGGIDBH(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, byte JGKAHBPHPFO)
	{
		return Lua.xlua_pack_int8_t(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static int HBDNEKBGAHI(IntPtr KAMIBMCMPJA, KJIFNBMDGOK AKPKKNCAPFN, int DMLAAAJAFLL)
	{
		return Lua.lua_gc(KAMIBMCMPJA, (int)AKPKKNCAPFN, DMLAAAJAFLL);
	}

	public static IntPtr IABEKBNFPIP(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, out IntPtr JPAEBGFDKGI)
	{
		return Lua.lua_tolstring(KAMIBMCMPJA, JFDBEBMJNEE, out JPAEBGFDKGI);
	}

	public static int DOCFKMDDCJI(IntPtr KAMIBMCMPJA, string DKMPBDOFJNA)
	{
		PCKNJDCHCKD(KAMIBMCMPJA, DKMPBDOFJNA);
		return 0;
	}

	public static int DAHMPLJBFNO(IntPtr KAMIBMCMPJA, int BPHCLKPIEIK, int HDKLGMDAHAF)
	{
		return Lua.lua_rawequal(KAMIBMCMPJA, BPHCLKPIEIK, HDKLGMDAHAF);
	}

	public static void AICFGEODFIP(IntPtr KAMIBMCMPJA)
	{
		APHGMBGPMNN(KAMIBMCMPJA, 0, 0);
	}

	public static bool MEMHAAGIKFC(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return KFCLOMNCKBK(KAMIBMCMPJA, KOGPPAADLEM) == FMPPFHIOMEA.LUA_TTHREAD;
	}

	public static void JHHNPIDHKEG(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_insert(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static bool OGEHCACHPFE(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float JGKAHBPHPFO)
	{
		return Lua.xlua_pack_float(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static int HAIAGGIFPDC(IntPtr KAMIBMCMPJA)
	{
		NNBBIJOFEIM(KAMIBMCMPJA);
		return 0;
	}

	public static bool BFILKIJKHHL(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float BJGCALDJPOF, out float BNCJJFALEKK, out float HNDFNCBDPJE)
	{
		return Lua.xlua_unpack_float3(OCHPJOOGPJG, MKEMAJFGGCH, out BJGCALDJPOF, out BNCJJFALEKK, out HNDFNCBDPJE);
	}

	public static int OGFOMHJICLF(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return Lua.xlua_gettypeid(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public static bool FPPDIDHPLLM(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out long JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_int64_t(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static void AMACIIDCECI(IntPtr KAMIBMCMPJA, string EFBNCCHMFCE)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			/*Error near IL_0006: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ >= /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_001b: Stack underflow*/* checked((ushort)/*Error near IL_001a: Stack underflow*/) / 6;
		/*Error near IL_001d: Unknown opcode: 0xCB*/;
	}

	public static void CCIJDFPPPOC(IntPtr KAMIBMCMPJA, int KJFEKOPKELJ, long JFDBEBMJNEE)
	{
		Lua.xlua_rawseti(KAMIBMCMPJA, KJFEKOPKELJ, JFDBEBMJNEE);
	}

	public static int JJNCGOBONGD(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return Lua.xlua_pgettable(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public static void EHKLBJDIMDG(IntPtr KAMIBMCMPJA, int JJDBINEHHEK)
	{
		Lua.luaL_where(KAMIBMCMPJA, JJDBINEHHEK);
	}

	public static void OBILIHLPHCD(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_replace(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int FLKBBFBIDEE(IntPtr KAMIBMCMPJA)
	{
		return Lua.luaopen_socket_core(KAMIBMCMPJA);
	}

	public static bool CGMNELMMJAG(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_isint64(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void FAAKKCPBKGO(IntPtr KAMIBMCMPJA, int ADJPNLHAAGF)
	{
		OEIKCAOKJNI(KAMIBMCMPJA, -ADJPNLHAAGF - 1);
	}

	public static int IBKLNCHCFAL(IntPtr KAMIBMCMPJA, int BPNAMLNEDMJ)
	{
		return Lua.xlua_tocsobj_safe(KAMIBMCMPJA, BPNAMLNEDMJ);
	}

	public static void JKBLHGGOOME(IntPtr KAMIBMCMPJA, int GPOBGIEPJFC)
	{
		ABLCLDHKKFF(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, GPOBGIEPJFC);
	}

	public static void KABBFANMKNP(IntPtr KAMIBMCMPJA, byte[] EFBNCCHMFCE)
	{
		if (EFBNCCHMFCE == null)
		{
			NNHPLOJOBFK(KAMIBMCMPJA);
		}
		else
		{
			KMHPKONFBGI(KAMIBMCMPJA, EFBNCCHMFCE, EFBNCCHMFCE.Length);
		}
	}

	public static int LLPPNMKPOGA(IntPtr KAMIBMCMPJA)
	{
		return Lua.gen_obj_indexer(KAMIBMCMPJA);
	}

	public static void BJNIHNMKBFA(IntPtr KAMIBMCMPJA, int GPOBGIEPJFC)
	{
		BLDGPBEAFEC(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE, GPOBGIEPJFC);
	}

	public static bool KPJFENOPNLO(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, long JGKAHBPHPFO)
	{
		return Lua.xlua_pack_int64_t(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static bool LPIJFALJKCK(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return KFCLOMNCKBK(KAMIBMCMPJA, KOGPPAADLEM) == FMPPFHIOMEA.LUA_TFUNCTION;
	}

	public static IntPtr KDKPHBOMHAA(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_topointer(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static bool KAIAKDBHHHO(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float BJGCALDJPOF, float BNCJJFALEKK, float HNDFNCBDPJE, float LBJHBBBGFCF, float IECHDLGMMFM)
	{
		return Lua.xlua_pack_float5(OCHPJOOGPJG, MKEMAJFGGCH, BJGCALDJPOF, BNCJJFALEKK, HNDFNCBDPJE, LBJHBBBGFCF, IECHDLGMMFM);
	}

	public static bool MKPHACPLGAA(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, int JGKAHBPHPFO)
	{
		return Lua.xlua_pack_int32_t(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static int BJCKOALCKMD()
	{
		return Lua.xlua_get_registry_index();
	}

	public static void KAEICPKFOHJ(IntPtr KAMIBMCMPJA, lua_CSFunction EPCOOECJFFH, int OHGNCLJIIIE = 0)
	{
		Lua.lua_pushstdcallcfunction(KAMIBMCMPJA, EPCOOECJFFH, OHGNCLJIIIE);
	}

	public static bool GNGKAFKNABO(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float BJGCALDJPOF, float BNCJJFALEKK, float HNDFNCBDPJE, float LBJHBBBGFCF)
	{
		return Lua.xlua_pack_float4(OCHPJOOGPJG, MKEMAJFGGCH, BJGCALDJPOF, BNCJJFALEKK, HNDFNCBDPJE, LBJHBBBGFCF);
	}

	public static bool CHGIIMIBEON(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float BJGCALDJPOF, out float BNCJJFALEKK, out float HNDFNCBDPJE, out float LBJHBBBGFCF, out float IECHDLGMMFM, out float ILGGAFMHJJF)
	{
		return Lua.xlua_unpack_float6(OCHPJOOGPJG, MKEMAJFGGCH, out BJGCALDJPOF, out BNCJJFALEKK, out HNDFNCBDPJE, out LBJHBBBGFCF, out IECHDLGMMFM, out ILGGAFMHJJF);
	}

	public static int MPAGJFKMGCI(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_rawget(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int GCMKMKHKMMI(IntPtr KAMIBMCMPJA)
	{
		return Lua.lua_gettop(KAMIBMCMPJA);
	}

	public static int NNBBIJOFEIM(IntPtr KAMIBMCMPJA)
	{
		return Lua.xlua_csharp_error(KAMIBMCMPJA);
	}

	public static bool ADAODKMLDOH(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_isuint64(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void ABLCLDHKKFF(IntPtr KAMIBMCMPJA, int KJFEKOPKELJ, long JFDBEBMJNEE)
	{
		Lua.xlua_rawgeti(KAMIBMCMPJA, KJFEKOPKELJ, JFDBEBMJNEE);
	}

	public static bool MBFHIMPKFKL(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out int JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_int32_t(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static IntPtr AIFIDKAJADI(IntPtr KAMIBMCMPJA, uint MICLJJNHJEA, int NHMONHMDPEK)
	{
		return Lua.xlua_pushstruct(KAMIBMCMPJA, MICLJJNHJEA, NHMONHMDPEK);
	}

	public static int DCADMICOHEI(IntPtr KAMIBMCMPJA, byte[] OCHPJOOGPJG, int MICLJJNHJEA, string LOFOELMBDBM)
	{
		return Lua.xluaL_loadbuffer(KAMIBMCMPJA, OCHPJOOGPJG, MICLJJNHJEA, LOFOELMBDBM);
	}

	public static void BCNMPIIDEFH(IntPtr KAMIBMCMPJA, string JHKANPKOLCP)
	{
		AMACIIDCECI(KAMIBMCMPJA, JHKANPKOLCP);
		MPAGJFKMGCI(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
	}

	public static byte[] GANBDDBLCCP(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		if (KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TSTRING)
		{
			IntPtr intPtr = IABEKBNFPIP(KAMIBMCMPJA, JFDBEBMJNEE, out var JPAEBGFDKGI);
			if (intPtr != IntPtr.Zero)
			{
				int num = JPAEBGFDKGI.ToInt32();
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				return array;
			}
		}
		return null;
	}

	public static int MPMDNPOOCJG(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA)
	{
		return Lua.xlua_psettable(KAMIBMCMPJA, OGDJMLEPNMA);
	}

	public static bool INIBIBICLDP(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TBOOLEAN;
	}

	public static int HILMAJAPBPN(IntPtr KAMIBMCMPJA)
	{
		return HILMAJAPBPN(KAMIBMCMPJA, LFKFJEIGKDG.MFGJCEJJJIE);
	}

	public static IntPtr IHNONBHJFHN(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_touserdata(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static int LKMFMDNABJN(IntPtr KAMIBMCMPJA, string JHKANPKOLCP)
	{
		return Lua.luaL_newmetatable(KAMIBMCMPJA, JHKANPKOLCP);
	}

	public static void KABBFANMKNP(IntPtr KAMIBMCMPJA, string EFBNCCHMFCE)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 8;
			/*Error near IL_0006: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ >= /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_001b: Stack underflow*/* checked((ushort)/*Error near IL_001a: Stack underflow*/) / 6;
		/*Error near IL_001d: Unknown opcode: 0xCB*/;
	}

	public static bool FPJDDKDMIBM(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_checkstack(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static IntPtr JDNOKAGHFCI(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_tothread(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void NAIBAIPIHAA(IntPtr KAMIBMCMPJA, IntPtr LFNIPDEBJCA, int OHGNCLJIIIE)
	{
		Lua.lua_pushcclosure(KAMIBMCMPJA, LFNIPDEBJCA, OHGNCLJIIIE);
	}

	public static int JCBHEGKBCDA(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, string LJOKKHADJFE)
	{
		return Lua.xlua_pgettable_bypath(KAMIBMCMPJA, OGDJMLEPNMA, LJOKKHADJFE);
	}

	public static bool BIBEIIAPJLE(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float BJGCALDJPOF, out float BNCJJFALEKK, out float HNDFNCBDPJE, out float LBJHBBBGFCF)
	{
		return Lua.xlua_unpack_float4(OCHPJOOGPJG, MKEMAJFGGCH, out BJGCALDJPOF, out BNCJJFALEKK, out HNDFNCBDPJE, out LBJHBBBGFCF);
	}

	public static void NNHPLOJOBFK(IntPtr KAMIBMCMPJA)
	{
		Lua.lua_pushnil(KAMIBMCMPJA);
	}

	public static void AJMLLMIMEOO(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_remove(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int JDGFHKKNLNG(IntPtr KAMIBMCMPJA, int BPNAMLNEDMJ)
	{
		return Lua.xlua_tocsobj_fast(KAMIBMCMPJA, BPNAMLNEDMJ);
	}

	public static void PDKHMDEMGCI(IntPtr KAMIBMCMPJA, double KOGPPAADLEM)
	{
		Lua.lua_pushnumber(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static long CCBJHMKPEPG(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_toint64(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static int LHGIEAPBEDA(IntPtr KAMIBMCMPJA)
	{
		return Lua.gen_obj_newindexer(KAMIBMCMPJA);
	}

	public static bool KBIHOEJCHLK(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float BJGCALDJPOF, float BNCJJFALEKK, float HNDFNCBDPJE, float LBJHBBBGFCF, float IECHDLGMMFM, float ILGGAFMHJJF)
	{
		return Lua.xlua_pack_float6(OCHPJOOGPJG, MKEMAJFGGCH, BJGCALDJPOF, BNCJJFALEKK, HNDFNCBDPJE, LBJHBBBGFCF, IECHDLGMMFM, ILGGAFMHJJF);
	}

	public static int OAKNKGFOKJA(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_next(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static int LFDCJMGEKHM(IntPtr KAMIBMCMPJA)
	{
		return Lua.lua_pushthread(KAMIBMCMPJA);
	}

	public static bool CKHNEELKHGD(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, double JGKAHBPHPFO)
	{
		return Lua.xlua_pack_double(OCHPJOOGPJG, MKEMAJFGGCH, JGKAHBPHPFO);
	}

	public static void BLDGPBEAFEC(IntPtr KAMIBMCMPJA, int KOGPPAADLEM, int JEOBKKJDPFE)
	{
		Lua.luaL_unref(KAMIBMCMPJA, KOGPPAADLEM, JEOBKKJDPFE);
	}

	public static bool OAJKAJEOPON(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, float BJGCALDJPOF, float BNCJJFALEKK, float HNDFNCBDPJE)
	{
		return Lua.xlua_pack_float3(OCHPJOOGPJG, MKEMAJFGGCH, BJGCALDJPOF, BNCJJFALEKK, HNDFNCBDPJE);
	}

	public static bool MGDJKBGHMIO(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_isnumber(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int FAOIDFECLLO(IntPtr KAMIBMCMPJA)
	{
		return Lua.gen_cls_indexer(KAMIBMCMPJA);
	}

	public static IntPtr OPLENAFCBFD(IntPtr KAMIBMCMPJA, lua_CSFunction DEHODIJJEGB)
	{
		return Lua.lua_atpanic(KAMIBMCMPJA, DEHODIJJEGB);
	}

	public static int DHBDALHKNJP(IntPtr KAMIBMCMPJA)
	{
		return Lua.luaopen_i64lib(KAMIBMCMPJA);
	}

	public static void OEIKCAOKJNI(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_settop(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static IntPtr BEAEOBMCBCD(IntPtr KAMIBMCMPJA)
	{
		return Lua.xlua_gl(KAMIBMCMPJA);
	}

	public static bool NOCLABLNHLE(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_float(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static void PAGJHFCMIGA(IntPtr KAMIBMCMPJA, IntPtr LFNIPDEBJCA, int OHGNCLJIIIE)
	{
		Lua.xlua_push_csharp_function(KAMIBMCMPJA, LFNIPDEBJCA, OHGNCLJIIIE);
	}

	public static IntPtr GPCKNEJMJPK(IntPtr KAMIBMCMPJA, int DBNGDLPEPOA, int OHGNCLJIIIE)
	{
		return Lua.lua_setupvalue(KAMIBMCMPJA, DBNGDLPEPOA, OHGNCLJIIIE);
	}

	public static double GNNKNPANCNO(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_tonumber(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static int FEOFMDIKLIG(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_setfenv(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static void LELCMJHGFGP(IntPtr KAMIBMCMPJA, long OHGNCLJIIIE)
	{
		Lua.lua_pushint64(KAMIBMCMPJA, OHGNCLJIIIE);
	}

	public static int FAKKMOKDLDJ(IntPtr KAMIBMCMPJA, string OCHPJOOGPJG, string LOFOELMBDBM)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(OCHPJOOGPJG);
		return DCADMICOHEI(KAMIBMCMPJA, bytes, bytes.Length, LOFOELMBDBM);
	}

	public static int GLPHBFIGBHJ(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_setmetatable(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int DFPBCNJPOBI(IntPtr KAMIBMCMPJA, int DJNBCMNFJAD, int IKKGKNACGIO)
	{
		return Lua.pcall_prepare(KAMIBMCMPJA, DJNBCMNFJAD, IKKGKNACGIO);
	}

	public static IntPtr CECNHIKEHMN()
	{
		return Lua.luaL_newstate();
	}

	public static int CENJEGCFMPN(IntPtr KAMIBMCMPJA, int HNBJJPJADNN)
	{
		return Lua.load_error_func(KAMIBMCMPJA, HNBJJPJADNN);
	}

	public static bool AOMGBGEBPPJ(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.lua_isstring(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static void FMNMEHIIJME(IntPtr KAMIBMCMPJA)
	{
		Lua.xlua_getloaders(KAMIBMCMPJA);
	}

	public static int HILMAJAPBPN(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return Lua.luaL_ref(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static ulong PPIKBPIBFJN(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_touint64(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void APHGMBGPMNN(IntPtr KAMIBMCMPJA, int JFBKGGMLIKC, int DKFCBCIFMDL)
	{
		Lua.lua_createtable(KAMIBMCMPJA, JFBKGGMLIKC, DKFCBCIFMDL);
	}

	public static bool PMHHCLBKHPB(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out byte NLEPJEHDPIN, out byte KAABCJHOAGA, out int LACAOHELMDG, out ulong NIAFILCBHMJ)
	{
		return Lua.xlua_unpack_decimal(OCHPJOOGPJG, MKEMAJFGGCH, out NLEPJEHDPIN, out KAABCJHOAGA, out LACAOHELMDG, out NIAFILCBHMJ);
	}

	public static void JENOLLFBEJP(IntPtr KAMIBMCMPJA, IntPtr JFDBEBMJNEE)
	{
		Lua.lua_pushlightuserdata(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void PEDBEACJGMG(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_pushvalue(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static void JLPABFBCPNM(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		Lua.lua_rawset(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static void NAJIEKBPGHP(IntPtr KAMIBMCMPJA, bool KOGPPAADLEM)
	{
		Lua.lua_pushboolean(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static bool FIAKEFODBIK(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, string EFBNCCHMFCE)
	{
		return FIAKEFODBIK(KAMIBMCMPJA, JFDBEBMJNEE, EFBNCCHMFCE, EFBNCCHMFCE.Length);
	}

	public static int NOGHCJEOIJA(IntPtr KAMIBMCMPJA, int JJHIEGJDPCP, int BBHFKIIOPHN)
	{
		return Lua.xlua_tryget_cachedud(KAMIBMCMPJA, JJHIEGJDPCP, BBHFKIIOPHN);
	}

	public static uint DADJPMHAEIN(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.xlua_touint(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static void JCAEAEBPNHF(IntPtr KAMIBMCMPJA, ulong OHGNCLJIIIE)
	{
		Lua.lua_pushuint64(KAMIBMCMPJA, OHGNCLJIIIE);
	}

	public static int IIIMPJNFFKH(IntPtr KAMIBMCMPJA)
	{
		return Lua.get_error_func_ref(KAMIBMCMPJA);
	}

	public static void PIKHOFLGJBI(IntPtr KAMIBMCMPJA, uint IMBDBDFDNLH)
	{
		Lua.xlua_pushuint(KAMIBMCMPJA, IMBDBDFDNLH);
	}

	public static bool KJPICIIOLOE(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return KFCLOMNCKBK(KAMIBMCMPJA, JFDBEBMJNEE) == FMPPFHIOMEA.LUA_TNIL;
	}

	public static int JIKOGEAHGNF()
	{
		return Lua.xlua_get_lib_version();
	}

	public static int PCKNJDCHCKD(IntPtr KAMIBMCMPJA, string DKMPBDOFJNA)
	{
		return Lua.xlua_csharp_str_error(KAMIBMCMPJA, DKMPBDOFJNA);
	}

	public static bool OJCLDAMBFNB(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE)
	{
		return Lua.lua_toboolean(KAMIBMCMPJA, JFDBEBMJNEE);
	}

	public static FMPPFHIOMEA KFCLOMNCKBK(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return (FMPPFHIOMEA)Lua.lua_type(KAMIBMCMPJA, KOGPPAADLEM);
	}

	public static int CBAGHCLEIKE(IntPtr KAMIBMCMPJA)
	{
		return Lua.gen_cls_newindexer(KAMIBMCMPJA);
	}

	public static int EEBHKGOBCGB(IntPtr KAMIBMCMPJA, int CBOCFNMGCJH, int GJJFKNEJGAJ, int FCLDIMCAJDH)
	{
		return Lua.lua_pcall(KAMIBMCMPJA, CBOCFNMGCJH, GJJFKNEJGAJ, FCLDIMCAJDH);
	}

	public static void EECGPNBGNEM(IntPtr KAMIBMCMPJA, int IMBDBDFDNLH)
	{
		Lua.xlua_pushinteger(KAMIBMCMPJA, IMBDBDFDNLH);
	}

	public HPOICJENMAH()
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

	public static bool ONKCLEDLDDM(IntPtr KAMIBMCMPJA, int KOGPPAADLEM)
	{
		return KFCLOMNCKBK(KAMIBMCMPJA, KOGPPAADLEM) == FMPPFHIOMEA.LUA_TTABLE;
	}

	public static uint LEKDJFJMFLJ(IntPtr KAMIBMCMPJA, int NOJCMAPEONF)
	{
		return Lua.xlua_objlen(KAMIBMCMPJA, NOJCMAPEONF);
	}

	public static bool JNFGABCICAE(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float BJGCALDJPOF, out float BNCJJFALEKK, out float HNDFNCBDPJE, out float LBJHBBBGFCF, out float IECHDLGMMFM)
	{
		return Lua.xlua_unpack_float5(OCHPJOOGPJG, MKEMAJFGGCH, out BJGCALDJPOF, out BNCJJFALEKK, out HNDFNCBDPJE, out LBJHBBBGFCF, out IECHDLGMMFM);
	}

	public static void PPJACFKFBJP(IntPtr KAMIBMCMPJA)
	{
		Lua.lua_close(KAMIBMCMPJA);
	}

	public static bool IHDOCKPOCOA(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out byte JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_int8_t(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static bool LPLGJADAGIF(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out double JGKAHBPHPFO)
	{
		return Lua.xlua_unpack_double(OCHPJOOGPJG, MKEMAJFGGCH, out JGKAHBPHPFO);
	}

	public static void KMHPKONFBGI(IntPtr KAMIBMCMPJA, byte[] EFBNCCHMFCE, int MICLJJNHJEA)
	{
		Lua.xlua_pushlstring(KAMIBMCMPJA, EFBNCCHMFCE, MICLJJNHJEA);
	}

	public static bool KEMFHOJKLEK(IntPtr OCHPJOOGPJG, int MKEMAJFGGCH, out float BJGCALDJPOF, out float BNCJJFALEKK)
	{
		return Lua.xlua_unpack_float2(OCHPJOOGPJG, MKEMAJFGGCH, out BJGCALDJPOF, out BNCJJFALEKK);
	}

	public static int EAHPOKOOCEG(IntPtr KAMIBMCMPJA, int OGDJMLEPNMA, string LJOKKHADJFE)
	{
		return Lua.xlua_psettable_bypath(KAMIBMCMPJA, OGDJMLEPNMA, LJOKKHADJFE);
	}

	public static void DDBCPMNIDJN(IntPtr KAMIBMCMPJA)
	{
		Lua.luaL_openlibs(KAMIBMCMPJA);
	}

	public static bool FIAKEFODBIK(IntPtr KAMIBMCMPJA, int JFDBEBMJNEE, string EFBNCCHMFCE, int FDNBFMIOAKD)
	{
		return Lua.xlua_is_eq_str(KAMIBMCMPJA, JFDBEBMJNEE, EFBNCCHMFCE, FDNBFMIOAKD);
	}

	public static int FCOJFNLKKPC(int OHGNCLJIIIE)
	{
		return Lua.xlua_upvalueindex(OHGNCLJIIIE);
	}

	public static void GJHGMELKFPH(IntPtr KAMIBMCMPJA)
	{
		Lua.luaopen_xlua(KAMIBMCMPJA);
	}
}
