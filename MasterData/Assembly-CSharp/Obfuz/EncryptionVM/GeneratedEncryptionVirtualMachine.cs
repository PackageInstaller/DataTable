using System;
using _0024c;

namespace Obfuz.EncryptionVM;

public class GeneratedEncryptionVirtualMachine : _0024m
{
	private const int kOpCodeBits = 8;

	private const int kOpCodeCount = 256;

	private const int kOpCodeMask = 255;

	private readonly int[] _secretKey;

	public override int OpCodeCount => 256;

	public GeneratedEncryptionVirtualMachine(byte[] p1)
	{
		_secretKey = _0024m._0024vyc(p1);
	}

	public override int Encrypt(int p1, int p2, int p3)
	{
		uint num = (uint)p2;
		uint num2 = 0u;
		while (num != 0)
		{
			uint num3 = num & 0xFF;
			num2 <<= 8;
			num2 |= num3;
			num >>= 8;
		}
		while (num2 != 0)
		{
			uint p4 = num2 & 0xFF;
			p1 = ExecuteEncrypt(p1, (int)p4, p3);
			num2 >>= 8;
		}
		return p1;
	}

	public override int Decrypt(int p1, int p2, int p3)
	{
		for (uint num = (uint)p2; num != 0; num >>= 8)
		{
			uint p4 = num & 0xFF;
			p1 = ExecuteDecrypt(p1, (int)p4, p3);
		}
		return p1;
	}

	private int ExecuteEncrypt(int p1, int p2, int p3)
	{
		switch (p2)
		{
		case 0:
			p1 = p1 * 598188269 + _secretKey[84] + p3;
			return p1;
		case 1:
		{
			p1 = p1 * 1350058129 + _secretKey[136];
			int num365 = p1 << 4;
			uint num366 = (uint)p1 >> 28;
			p1 = num365 | (int)num366;
			p1 ^= 0x6C536C05 ^ p3;
			return p1;
		}
		case 2:
		{
			p1 = p1 * -1144218503 + _secretKey[246];
			p1 ^= -1498541961 ^ p3;
			int num363 = p1 << 5;
			uint num364 = (uint)p1 >> 27;
			p1 = num363 | (int)num364;
			return p1;
		}
		case 3:
		{
			p1 += -1207833585 + _secretKey[26];
			int num361 = p1;
			uint num362 = (uint)p1;
			p1 = num361 | (int)num362;
			p1 ^= 0x1C0C97E ^ p3;
			return p1;
		}
		case 4:
		{
			int num359 = p1 << 18;
			uint num360 = (uint)p1 >> 14;
			p1 = (int)(((uint)num359 | num360) ^ (uint)_secretKey[85]) + p3;
			return p1;
		}
		case 5:
		{
			p1 = p1 * -1447238259 + _secretKey[165];
			p1 ^= 0x5228B1E ^ p3;
			int num357 = p1;
			uint num358 = (uint)p1;
			p1 = num357 | (int)num358;
			return p1;
		}
		case 6:
		{
			p1 += -1856354856 + _secretKey[178];
			int num355 = p1 << 29;
			uint num356 = (uint)p1 >> 3;
			p1 = num355 | (int)num356;
			p1 ^= -1262500500 ^ p3;
			return p1;
		}
		case 7:
			p1 = ((p1 ^ _secretKey[53]) + p3) ^ 0x27AA2F45;
			return p1;
		case 8:
		{
			p1 ^= -1044567439 ^ p3;
			p1 = p1 * -1860181607 + _secretKey[206];
			int num353 = p1 << 16;
			uint num354 = (uint)p1 >> 16;
			p1 = num353 | (int)num354;
			return p1;
		}
		case 9:
			p1 = p1 * 522878123 + _secretKey[196] + p3;
			return p1;
		case 10:
		{
			p1 ^= -755609206 ^ p3;
			p1 += -1035239660 + _secretKey[199];
			int num351 = p1 << 10;
			uint num352 = (uint)p1 >> 22;
			p1 = num351 | (int)num352;
			return p1;
		}
		case 11:
			p1 = ((p1 + _secretKey[89]) ^ p3) + -1177184477;
			return p1;
		case 12:
		{
			int num349 = p1 << 29;
			uint num350 = (uint)p1 >> 3;
			p1 = (int)(((uint)num349 | num350) ^ (uint)_secretKey[23]) + p3;
			return p1;
		}
		case 13:
		{
			p1 ^= -1510419150 ^ p3;
			p1 = p1 * -93709937 + _secretKey[68];
			int num347 = p1 << 19;
			uint num348 = (uint)p1 >> 13;
			p1 = num347 | (int)num348;
			return p1;
		}
		case 14:
		{
			p1 = p1 * 2015893433 + _secretKey[156];
			int num345 = p1 << 6;
			uint num346 = (uint)p1 >> 26;
			p1 = num345 | (int)num346;
			p1 ^= -1134639492 ^ p3;
			return p1;
		}
		case 15:
		{
			int num343 = p1 << 7;
			uint num344 = (uint)p1 >> 25;
			p1 = (int)(((uint)num343 | num344) ^ (uint)_secretKey[95]) + p3;
			return p1;
		}
		case 16:
		{
			p1 ^= -759315565 ^ p3;
			p1 = p1 * -436699251 + _secretKey[79];
			int num341 = p1 << 6;
			uint num342 = (uint)p1 >> 26;
			p1 = num341 | (int)num342;
			return p1;
		}
		case 17:
		{
			p1 = p1 * 1266530571 + _secretKey[75];
			int num339 = p1 << 2;
			uint num340 = (uint)p1 >> 30;
			p1 = num339 | (int)num340;
			p1 ^= -3885258 ^ p3;
			return p1;
		}
		case 18:
		{
			p1 = p1 * -259404705 + _secretKey[153];
			p1 ^= 0x47FABA0B ^ p3;
			int num337 = p1 << 9;
			uint num338 = (uint)p1 >> 23;
			p1 = num337 | (int)num338;
			return p1;
		}
		case 19:
		{
			p1 = p1 * 1042624059 + _secretKey[86];
			int num335 = p1 << 11;
			uint num336 = (uint)p1 >> 21;
			p1 = num335 | (int)num336;
			p1 ^= 0x2F40B213 ^ p3;
			return p1;
		}
		case 20:
			p1 = ((p1 + _secretKey[194]) ^ p3) + -512520382;
			return p1;
		case 21:
			p1 = ((p1 ^ _secretKey[195]) + p3) ^ -1864951858;
			return p1;
		case 22:
		{
			int num333 = p1 << 15;
			uint num334 = (uint)p1 >> 17;
			p1 = (int)(((uint)num333 | num334) ^ (uint)_secretKey[2]) + p3;
			return p1;
		}
		case 23:
			p1 = p1 * -463118297 + _secretKey[203] + p3;
			return p1;
		case 24:
			p1 = ((p1 + _secretKey[110]) ^ p3) + 2026667919;
			return p1;
		case 25:
		{
			p1 += 848657810 + _secretKey[133];
			p1 ^= 0x176842D5 ^ p3;
			int num331 = p1 << 15;
			uint num332 = (uint)p1 >> 17;
			p1 = num331 | (int)num332;
			return p1;
		}
		case 26:
		{
			int num329 = p1 << 5;
			uint num330 = (uint)p1 >> 27;
			p1 = (int)(((uint)num329 | num330) ^ (uint)_secretKey[93]) + p3;
			return p1;
		}
		case 27:
		{
			p1 ^= 0x4D2AFA9E ^ p3;
			p1 += 1284012732 + _secretKey[58];
			int num327 = p1 << 30;
			uint num328 = (uint)p1 >> 2;
			p1 = num327 | (int)num328;
			return p1;
		}
		case 28:
		{
			p1 ^= -1438081752 ^ p3;
			p1 = p1 * -1171400509 + _secretKey[138];
			int num325 = p1 << 29;
			uint num326 = (uint)p1 >> 3;
			p1 = num325 | (int)num326;
			return p1;
		}
		case 29:
		{
			int num323 = p1 << 6;
			uint num324 = (uint)p1 >> 26;
			p1 = (int)(((uint)num323 | num324) ^ (uint)_secretKey[240]) + p3;
			return p1;
		}
		case 30:
		{
			p1 = p1 * 1892661727 + _secretKey[215];
			int num321 = p1 << 24;
			uint num322 = (uint)p1 >> 8;
			p1 = num321 | (int)num322;
			p1 ^= 0x5F0B948D ^ p3;
			return p1;
		}
		case 31:
		{
			int num319 = p1 << 19;
			uint num320 = (uint)p1 >> 13;
			p1 = (int)(((uint)num319 | num320) ^ (uint)_secretKey[49]) + p3;
			return p1;
		}
		case 32:
		{
			p1 ^= 0xD7B6F1F ^ p3;
			p1 += -1038657413 + _secretKey[247];
			int num317 = p1 << 17;
			uint num318 = (uint)p1 >> 15;
			p1 = num317 | (int)num318;
			return p1;
		}
		case 33:
		{
			p1 ^= -484591087 ^ p3;
			p1 += 459902223 + _secretKey[252];
			int num315 = p1 << 23;
			uint num316 = (uint)p1 >> 9;
			p1 = num315 | (int)num316;
			return p1;
		}
		case 34:
		{
			p1 = p1 * -1382643267 + _secretKey[211];
			p1 ^= 0x46B64B6C ^ p3;
			int num313 = p1 << 14;
			uint num314 = (uint)p1 >> 18;
			p1 = num313 | (int)num314;
			return p1;
		}
		case 35:
		{
			p1 ^= 0x62D53F1D ^ p3;
			p1 += -283413931 + _secretKey[235];
			int num311 = p1 << 15;
			uint num312 = (uint)p1 >> 17;
			p1 = num311 | (int)num312;
			return p1;
		}
		case 36:
			p1 = ((p1 ^ _secretKey[90]) + p3) ^ -1892941953;
			return p1;
		case 37:
		{
			p1 ^= -1297440001 ^ p3;
			p1 = p1 * -1166749617 + _secretKey[111];
			int num309 = p1 << 31;
			uint num310 = (uint)p1 >> 1;
			p1 = num309 | (int)num310;
			return p1;
		}
		case 38:
		{
			p1 = p1 * -375439505 + _secretKey[213];
			int num307 = p1 << 31;
			uint num308 = (uint)p1 >> 1;
			p1 = num307 | (int)num308;
			p1 ^= 0x50A78FC6 ^ p3;
			return p1;
		}
		case 39:
		{
			p1 ^= -934836680 ^ p3;
			p1 += 873171360 + _secretKey[72];
			int num305 = p1 << 20;
			uint num306 = (uint)p1 >> 12;
			p1 = num305 | (int)num306;
			return p1;
		}
		case 40:
		{
			p1 = p1 * 1427441479 + _secretKey[140];
			p1 ^= -28088263 ^ p3;
			int num303 = p1 << 18;
			uint num304 = (uint)p1 >> 14;
			p1 = num303 | (int)num304;
			return p1;
		}
		case 41:
		{
			p1 += 969234286 + _secretKey[116];
			int num301 = p1 << 1;
			uint num302 = (uint)p1 >> 31;
			p1 = num301 | (int)num302;
			p1 ^= -312111197 ^ p3;
			return p1;
		}
		case 42:
			p1 = p1 * -1130955295 + _secretKey[29] + p3;
			return p1;
		case 43:
		{
			int num299 = p1 << 28;
			uint num300 = (uint)p1 >> 4;
			p1 = (int)(((uint)num299 | num300) ^ (uint)_secretKey[1]) + p3;
			return p1;
		}
		case 44:
		{
			int num297 = p1 << 4;
			uint num298 = (uint)p1 >> 28;
			p1 = (int)(((uint)num297 | num298) ^ (uint)_secretKey[184]) + p3;
			return p1;
		}
		case 45:
		{
			p1 = p1 * -1782633617 + _secretKey[199];
			p1 ^= 0x3FA9575C ^ p3;
			int num295 = p1 << 18;
			uint num296 = (uint)p1 >> 14;
			p1 = num295 | (int)num296;
			return p1;
		}
		case 46:
		{
			p1 ^= 0xBB27987 ^ p3;
			p1 = p1 * -1852817781 + _secretKey[200];
			int num293 = p1 << 1;
			uint num294 = (uint)p1 >> 31;
			p1 = num293 | (int)num294;
			return p1;
		}
		case 47:
		{
			p1 = p1 * -50587953 + _secretKey[10];
			p1 ^= -1964107221 ^ p3;
			int num291 = p1 << 7;
			uint num292 = (uint)p1 >> 25;
			p1 = num291 | (int)num292;
			return p1;
		}
		case 48:
		{
			p1 = p1 * 1216851115 + _secretKey[238];
			p1 ^= -38668552 ^ p3;
			int num289 = p1 << 18;
			uint num290 = (uint)p1 >> 14;
			p1 = num289 | (int)num290;
			return p1;
		}
		case 49:
			p1 = p1 * -2133817615 + _secretKey[172] + p3;
			return p1;
		case 50:
		{
			p1 += 1412414820 + _secretKey[219];
			p1 ^= -2098495662 ^ p3;
			int num287 = p1 << 11;
			uint num288 = (uint)p1 >> 21;
			p1 = num287 | (int)num288;
			return p1;
		}
		case 51:
		{
			int num285 = p1 << 10;
			uint num286 = (uint)p1 >> 22;
			p1 = (int)(((uint)num285 | num286) ^ (uint)_secretKey[97]) + p3;
			return p1;
		}
		case 52:
		{
			p1 = p1 * -1791837593 + _secretKey[63];
			int num283 = p1 << 24;
			uint num284 = (uint)p1 >> 8;
			p1 = num283 | (int)num284;
			p1 ^= -21948406 ^ p3;
			return p1;
		}
		case 53:
		{
			int num281 = p1 << 7;
			uint num282 = (uint)p1 >> 25;
			p1 = (int)(((uint)num281 | num282) ^ (uint)_secretKey[221]) + p3;
			return p1;
		}
		case 54:
			p1 = p1 * -1220403071 + _secretKey[96] + p3;
			return p1;
		case 55:
		{
			p1 = p1 * -867896207 + _secretKey[29];
			int num279 = p1 << 29;
			uint num280 = (uint)p1 >> 3;
			p1 = num279 | (int)num280;
			p1 ^= -1022882984 ^ p3;
			return p1;
		}
		case 56:
		{
			p1 ^= 0x7E7C55EA ^ p3;
			p1 = p1 * 957274637 + _secretKey[235];
			int num277 = p1 << 12;
			uint num278 = (uint)p1 >> 20;
			p1 = num277 | (int)num278;
			return p1;
		}
		case 57:
		{
			p1 += -503448718 + _secretKey[175];
			int num275 = p1 << 21;
			uint num276 = (uint)p1 >> 11;
			p1 = num275 | (int)num276;
			p1 ^= -720824840 ^ p3;
			return p1;
		}
		case 58:
			p1 = p1 * -280528271 + _secretKey[231] + p3;
			return p1;
		case 59:
		{
			int num273 = p1 << 19;
			uint num274 = (uint)p1 >> 13;
			p1 = (int)(((uint)num273 | num274) ^ (uint)_secretKey[75]) + p3;
			return p1;
		}
		case 60:
		{
			p1 = p1 * -1403438719 + _secretKey[171];
			int num271 = p1 << 27;
			uint num272 = (uint)p1 >> 5;
			p1 = num271 | (int)num272;
			p1 ^= 0x54AED587 ^ p3;
			return p1;
		}
		case 61:
		{
			p1 ^= 0x516F5E53 ^ p3;
			p1 = p1 * -1583570963 + _secretKey[84];
			int num269 = p1 << 15;
			uint num270 = (uint)p1 >> 17;
			p1 = num269 | (int)num270;
			return p1;
		}
		case 62:
		{
			p1 = p1 * 24444809 + _secretKey[132];
			p1 ^= -1974823163 ^ p3;
			int num267 = p1 << 6;
			uint num268 = (uint)p1 >> 26;
			p1 = num267 | (int)num268;
			return p1;
		}
		case 63:
		{
			int num265 = p1 << 22;
			uint num266 = (uint)p1 >> 10;
			p1 = (int)(((uint)num265 | num266) ^ (uint)_secretKey[119]) + p3;
			return p1;
		}
		case 64:
			p1 = ((p1 ^ _secretKey[15]) + p3) ^ 0x4B3DE3D0;
			return p1;
		case 65:
			p1 = ((p1 + _secretKey[126]) ^ p3) + 1780280992;
			return p1;
		case 66:
		{
			p1 = p1 * -1871888237 + _secretKey[85];
			p1 ^= -1198162446 ^ p3;
			int num263 = p1 << 13;
			uint num264 = (uint)p1 >> 19;
			p1 = num263 | (int)num264;
			return p1;
		}
		case 67:
			p1 = p1 * 931252767 + _secretKey[128] + p3;
			return p1;
		case 68:
		{
			int num261 = p1 << 24;
			uint num262 = (uint)p1 >> 8;
			p1 = (int)(((uint)num261 | num262) ^ (uint)_secretKey[178]) + p3;
			return p1;
		}
		case 69:
			p1 = ((p1 ^ _secretKey[61]) + p3) ^ 0x6250426C;
			return p1;
		case 70:
		{
			p1 = p1 * -100486091 + _secretKey[83];
			int num259 = p1 << 17;
			uint num260 = (uint)p1 >> 15;
			p1 = num259 | (int)num260;
			p1 ^= 0x329D5699 ^ p3;
			return p1;
		}
		case 71:
		{
			int num257 = p1 << 16;
			uint num258 = (uint)p1 >> 16;
			p1 = (int)(((uint)num257 | num258) ^ (uint)_secretKey[169]) + p3;
			return p1;
		}
		case 72:
		{
			p1 ^= 0x3FACC4C4 ^ p3;
			p1 += -2092062916 + _secretKey[138];
			int num255 = p1 << 20;
			uint num256 = (uint)p1 >> 12;
			p1 = num255 | (int)num256;
			return p1;
		}
		case 73:
			p1 = p1 * -729679733 + _secretKey[34] + p3;
			return p1;
		case 74:
		{
			p1 = p1 * -1624925351 + _secretKey[30];
			int num253 = p1 << 29;
			uint num254 = (uint)p1 >> 3;
			p1 = num253 | (int)num254;
			p1 ^= -145743337 ^ p3;
			return p1;
		}
		case 75:
		{
			p1 = p1 * -1768166349 + _secretKey[142];
			int num251 = p1 << 4;
			uint num252 = (uint)p1 >> 28;
			p1 = num251 | (int)num252;
			p1 ^= 0x10BED2D3 ^ p3;
			return p1;
		}
		case 76:
			p1 = p1 * -1708700487 + _secretKey[156] + p3;
			return p1;
		case 77:
		{
			p1 += 314625916 + _secretKey[192];
			int num249 = p1 << 7;
			uint num250 = (uint)p1 >> 25;
			p1 = num249 | (int)num250;
			p1 ^= 0x3150155F ^ p3;
			return p1;
		}
		case 78:
			p1 = p1 * 875189907 + _secretKey[141] + p3;
			return p1;
		case 79:
		{
			p1 += 1607953190 + _secretKey[133];
			p1 ^= -11549173 ^ p3;
			int num247 = p1 << 11;
			uint num248 = (uint)p1 >> 21;
			p1 = num247 | (int)num248;
			return p1;
		}
		case 80:
		{
			p1 ^= -1454482890 ^ p3;
			p1 += 687186546 + _secretKey[95];
			int num245 = p1 << 25;
			uint num246 = (uint)p1 >> 7;
			p1 = num245 | (int)num246;
			return p1;
		}
		case 81:
			p1 = ((p1 ^ _secretKey[195]) + p3) ^ 0x3091C9A9;
			return p1;
		case 82:
		{
			p1 += 1998643542 + _secretKey[171];
			int num243 = p1 << 19;
			uint num244 = (uint)p1 >> 13;
			p1 = num243 | (int)num244;
			p1 ^= 0xCB6DB26 ^ p3;
			return p1;
		}
		case 83:
		{
			p1 += 542686146 + _secretKey[249];
			int num241 = p1 << 14;
			uint num242 = (uint)p1 >> 18;
			p1 = num241 | (int)num242;
			p1 ^= -696314173 ^ p3;
			return p1;
		}
		case 84:
		{
			p1 += 1734820207 + _secretKey[2];
			int num239 = p1 << 9;
			uint num240 = (uint)p1 >> 23;
			p1 = num239 | (int)num240;
			p1 ^= 0x7137F27 ^ p3;
			return p1;
		}
		case 85:
			p1 = ((p1 ^ _secretKey[143]) + p3) ^ 0x5C9BBC9A;
			return p1;
		case 86:
		{
			p1 += -217984331 + _secretKey[146];
			int num237 = p1 << 5;
			uint num238 = (uint)p1 >> 27;
			p1 = num237 | (int)num238;
			p1 ^= -1402843691 ^ p3;
			return p1;
		}
		case 87:
			p1 = p1 * 1078374119 + _secretKey[5] + p3;
			return p1;
		case 88:
		{
			p1 = p1 * -975647447 + _secretKey[158];
			int num235 = p1 << 28;
			uint num236 = (uint)p1 >> 4;
			p1 = num235 | (int)num236;
			p1 ^= -2044505542 ^ p3;
			return p1;
		}
		case 89:
			p1 = ((p1 + _secretKey[40]) ^ p3) + -1213654475;
			return p1;
		case 90:
		{
			p1 ^= -1886972278 ^ p3;
			p1 = p1 * 275510141 + _secretKey[206];
			int num233 = p1 << 6;
			uint num234 = (uint)p1 >> 26;
			p1 = num233 | (int)num234;
			return p1;
		}
		case 91:
		{
			p1 += -1724625239 + _secretKey[223];
			int num231 = p1 << 23;
			uint num232 = (uint)p1 >> 9;
			p1 = num231 | (int)num232;
			p1 ^= -979249928 ^ p3;
			return p1;
		}
		case 92:
			p1 = ((p1 ^ _secretKey[83]) + p3) ^ -1104541704;
			return p1;
		case 93:
			p1 = ((p1 ^ _secretKey[31]) + p3) ^ 0x128BC648;
			return p1;
		case 94:
		{
			p1 ^= 0x6F198F7 ^ p3;
			p1 = p1 * 13120561 + _secretKey[176];
			int num229 = p1 << 17;
			uint num230 = (uint)p1 >> 15;
			p1 = num229 | (int)num230;
			return p1;
		}
		case 95:
		{
			p1 = p1 * -1932552195 + _secretKey[87];
			int num227 = p1 << 2;
			uint num228 = (uint)p1 >> 30;
			p1 = num227 | (int)num228;
			p1 ^= 0x7F29AEBD ^ p3;
			return p1;
		}
		case 96:
		{
			p1 = p1 * 126641773 + _secretKey[174];
			int num225 = p1 << 16;
			uint num226 = (uint)p1 >> 16;
			p1 = num225 | (int)num226;
			p1 ^= 0xD71641D ^ p3;
			return p1;
		}
		case 97:
		{
			p1 = p1 * -1013570837 + _secretKey[175];
			int num223 = p1 << 1;
			uint num224 = (uint)p1 >> 31;
			p1 = num223 | (int)num224;
			p1 ^= -1703839105 ^ p3;
			return p1;
		}
		case 98:
		{
			p1 ^= -447564571 ^ p3;
			p1 += -1783079937 + _secretKey[78];
			int num221 = p1 << 15;
			uint num222 = (uint)p1 >> 17;
			p1 = num221 | (int)num222;
			return p1;
		}
		case 99:
			p1 = ((p1 ^ _secretKey[111]) + p3) ^ -316631669;
			return p1;
		case 100:
		{
			p1 ^= -405694625 ^ p3;
			p1 = p1 * 1711408839 + _secretKey[252];
			int num219 = p1 << 24;
			uint num220 = (uint)p1 >> 8;
			p1 = num219 | (int)num220;
			return p1;
		}
		case 101:
		{
			p1 = p1 * -910384311 + _secretKey[212];
			p1 ^= -1551058348 ^ p3;
			int num217 = p1 << 6;
			uint num218 = (uint)p1 >> 26;
			p1 = num217 | (int)num218;
			return p1;
		}
		case 102:
			p1 = ((p1 + _secretKey[18]) ^ p3) + -853736135;
			return p1;
		case 103:
			p1 = ((p1 + _secretKey[116]) ^ p3) + 1321376878;
			return p1;
		case 104:
		{
			p1 = p1 * 1039555235 + _secretKey[7];
			int num215 = p1;
			uint num216 = (uint)p1;
			p1 = num215 | (int)num216;
			p1 ^= 0x2049A51D ^ p3;
			return p1;
		}
		case 105:
		{
			p1 += -822594180 + _secretKey[1];
			int num213 = p1 << 4;
			uint num214 = (uint)p1 >> 28;
			p1 = num213 | (int)num214;
			p1 ^= 0x4621A084 ^ p3;
			return p1;
		}
		case 106:
			p1 = ((p1 + _secretKey[110]) ^ p3) + -882893600;
			return p1;
		case 107:
		{
			p1 = p1 * -346726819 + _secretKey[114];
			int num211 = p1 << 23;
			uint num212 = (uint)p1 >> 9;
			p1 = num211 | (int)num212;
			p1 ^= -1566546809 ^ p3;
			return p1;
		}
		case 108:
			p1 = p1 * -981516343 + _secretKey[97] + p3;
			return p1;
		case 109:
		{
			p1 ^= -72794161 ^ p3;
			p1 += 1161425930 + _secretKey[43];
			int num209 = p1 << 7;
			uint num210 = (uint)p1 >> 25;
			p1 = num209 | (int)num210;
			return p1;
		}
		case 110:
			p1 = ((p1 + _secretKey[238]) ^ p3) + -1619543125;
			return p1;
		case 111:
		{
			p1 ^= 0x45C3C9F2 ^ p3;
			p1 += -1766468683 + _secretKey[241];
			int num207 = p1 << 12;
			uint num208 = (uint)p1 >> 20;
			p1 = num207 | (int)num208;
			return p1;
		}
		case 112:
		{
			p1 += 251687012 + _secretKey[219];
			p1 ^= 0x1340E252 ^ p3;
			int num205 = p1 << 11;
			uint num206 = (uint)p1 >> 21;
			p1 = num205 | (int)num206;
			return p1;
		}
		case 113:
			p1 = ((p1 + _secretKey[97]) ^ p3) + -1049972438;
			return p1;
		case 114:
		{
			p1 ^= -492239002 ^ p3;
			p1 = p1 * -1496840897 + _secretKey[216];
			int num203 = p1 << 10;
			uint num204 = (uint)p1 >> 22;
			p1 = num203 | (int)num204;
			return p1;
		}
		case 115:
			p1 = ((p1 + _secretKey[221]) ^ p3) + -748126329;
			return p1;
		case 116:
		{
			p1 += -441051263 + _secretKey[96];
			p1 ^= -5933889 ^ p3;
			int num201 = p1 << 17;
			uint num202 = (uint)p1 >> 15;
			p1 = num201 | (int)num202;
			return p1;
		}
		case 117:
		{
			p1 = p1 * -1850062787 + _secretKey[88];
			int num199 = p1 << 11;
			uint num200 = (uint)p1 >> 21;
			p1 = num199 | (int)num200;
			p1 ^= 0x206B2EEA ^ p3;
			return p1;
		}
		case 118:
			p1 = p1 * -747527445 + _secretKey[140] + p3;
			return p1;
		case 119:
		{
			int num197 = p1 << 18;
			uint num198 = (uint)p1 >> 14;
			p1 = (int)(((uint)num197 | num198) ^ (uint)_secretKey[175]) + p3;
			return p1;
		}
		case 120:
		{
			p1 = p1 * 345252089 + _secretKey[57];
			int num195 = p1 << 16;
			uint num196 = (uint)p1 >> 16;
			p1 = num195 | (int)num196;
			p1 ^= 0x4D84BCE7 ^ p3;
			return p1;
		}
		case 121:
		{
			p1 ^= -547380749 ^ p3;
			p1 += 678597707 + _secretKey[119];
			int num193 = p1 << 1;
			uint num194 = (uint)p1 >> 31;
			p1 = num193 | (int)num194;
			return p1;
		}
		case 122:
		{
			p1 ^= 0x28BEEFBB ^ p3;
			p1 = p1 * -145367929 + _secretKey[191];
			int num191 = p1 << 19;
			uint num192 = (uint)p1 >> 13;
			p1 = num191 | (int)num192;
			return p1;
		}
		case 123:
		{
			int num189 = p1 << 20;
			uint num190 = (uint)p1 >> 12;
			p1 = (int)(((uint)num189 | num190) ^ (uint)_secretKey[15]) + p3;
			return p1;
		}
		case 124:
		{
			int num187 = p1 << 8;
			uint num188 = (uint)p1 >> 24;
			p1 = (int)(((uint)num187 | num188) ^ (uint)_secretKey[132]) + p3;
			return p1;
		}
		case 125:
			p1 = p1 * 1436085223 + _secretKey[120] + p3;
			return p1;
		case 126:
			p1 = ((p1 + _secretKey[197]) ^ p3) + -1374139785;
			return p1;
		case 127:
		{
			int num185 = p1 << 15;
			uint num186 = (uint)p1 >> 17;
			p1 = (int)(((uint)num185 | num186) ^ (uint)_secretKey[26]) + p3;
			return p1;
		}
		case 128:
		{
			p1 ^= 0x545B777E ^ p3;
			p1 += 723646816 + _secretKey[146];
			int num183 = p1 << 21;
			uint num184 = (uint)p1 >> 11;
			p1 = num183 | (int)num184;
			return p1;
		}
		case 129:
		{
			p1 += 1410706317 + _secretKey[165];
			int num181 = p1 << 30;
			uint num182 = (uint)p1 >> 2;
			p1 = num181 | (int)num182;
			p1 ^= 0x7F187A80 ^ p3;
			return p1;
		}
		case 130:
		{
			p1 ^= 0x4B65EFD8 ^ p3;
			p1 += -483221582 + _secretKey[93];
			int num179 = p1 << 12;
			uint num180 = (uint)p1 >> 20;
			p1 = num179 | (int)num180;
			return p1;
		}
		case 131:
		{
			p1 += -1872731835 + _secretKey[53];
			p1 ^= 0x5B4D8553 ^ p3;
			int num177 = p1 << 17;
			uint num178 = (uint)p1 >> 15;
			p1 = num177 | (int)num178;
			return p1;
		}
		case 132:
		{
			p1 += 264114638 + _secretKey[240];
			p1 ^= 0x12475CA9 ^ p3;
			int num175 = p1 << 10;
			uint num176 = (uint)p1 >> 22;
			p1 = num175 | (int)num176;
			return p1;
		}
		case 133:
		{
			p1 += 824712252 + _secretKey[138];
			int num173 = p1 << 20;
			uint num174 = (uint)p1 >> 12;
			p1 = num173 | (int)num174;
			p1 ^= -1266414649 ^ p3;
			return p1;
		}
		case 134:
		{
			p1 += -766337246 + _secretKey[35];
			int num171 = p1 << 25;
			uint num172 = (uint)p1 >> 7;
			p1 = num171 | (int)num172;
			p1 ^= 0x7F2E3F1E ^ p3;
			return p1;
		}
		case 135:
		{
			p1 += -1997614825 + _secretKey[165];
			p1 ^= 0x64590332 ^ p3;
			int num169 = p1 << 14;
			uint num170 = (uint)p1 >> 18;
			p1 = num169 | (int)num170;
			return p1;
		}
		case 136:
		{
			p1 = p1 * 278699987 + _secretKey[57];
			p1 ^= -1305042504 ^ p3;
			int num167 = p1 << 28;
			uint num168 = (uint)p1 >> 4;
			p1 = num167 | (int)num168;
			return p1;
		}
		case 137:
		{
			int num165 = p1 << 28;
			uint num166 = (uint)p1 >> 4;
			p1 = (int)(((uint)num165 | num166) ^ (uint)_secretKey[192]) + p3;
			return p1;
		}
		case 138:
			p1 = ((p1 ^ _secretKey[135]) + p3) ^ 0x663C3A5F;
			return p1;
		case 139:
			p1 = p1 * 1809423757 + _secretKey[79] + p3;
			return p1;
		case 140:
		{
			p1 += -408450171 + _secretKey[11];
			int num163 = p1 << 11;
			uint num164 = (uint)p1 >> 21;
			p1 = num163 | (int)num164;
			p1 ^= 0x300F77A2 ^ p3;
			return p1;
		}
		case 141:
			p1 = ((p1 + _secretKey[95]) ^ p3) + -433941646;
			return p1;
		case 142:
		{
			p1 += 1775820811 + _secretKey[169];
			p1 ^= 0x7F1AEFC3 ^ p3;
			int num161 = p1 << 26;
			uint num162 = (uint)p1 >> 6;
			p1 = num161 | (int)num162;
			return p1;
		}
		case 143:
		{
			p1 = p1 * 457346731 + _secretKey[19];
			p1 ^= 0x6CF7226 ^ p3;
			int num159 = p1 << 2;
			uint num160 = (uint)p1 >> 30;
			p1 = num159 | (int)num160;
			return p1;
		}
		case 144:
		{
			p1 += -650723591 + _secretKey[206];
			int num157 = p1 << 3;
			uint num158 = (uint)p1 >> 29;
			p1 = num157 | (int)num158;
			p1 ^= -1181275232 ^ p3;
			return p1;
		}
		case 145:
			p1 = p1 * 1369495811 + _secretKey[169] + p3;
			return p1;
		case 146:
			p1 = ((p1 ^ _secretKey[154]) + p3) ^ -1297404981;
			return p1;
		case 147:
		{
			p1 = p1 * 787548271 + _secretKey[181];
			int num155 = p1 << 18;
			uint num156 = (uint)p1 >> 14;
			p1 = num155 | (int)num156;
			p1 ^= 0x2FC92085 ^ p3;
			return p1;
		}
		case 148:
		{
			p1 += -1933121809 + _secretKey[230];
			p1 ^= 0x5D662B05 ^ p3;
			int num153 = p1 << 29;
			uint num154 = (uint)p1 >> 3;
			p1 = num153 | (int)num154;
			return p1;
		}
		case 149:
		{
			int num151 = p1 << 30;
			uint num152 = (uint)p1 >> 2;
			p1 = (int)(((uint)num151 | num152) ^ (uint)_secretKey[188]) + p3;
			return p1;
		}
		case 150:
		{
			int num149 = p1 << 30;
			uint num150 = (uint)p1 >> 2;
			p1 = (int)(((uint)num149 | num150) ^ (uint)_secretKey[53]) + p3;
			return p1;
		}
		case 151:
			p1 = ((p1 + _secretKey[138]) ^ p3) + -2119615805;
			return p1;
		case 152:
		{
			p1 = p1 * 1289692111 + _secretKey[102];
			int num147 = p1 << 16;
			uint num148 = (uint)p1 >> 16;
			p1 = num147 | (int)num148;
			p1 ^= 0xD30A7A9 ^ p3;
			return p1;
		}
		case 153:
		{
			p1 = p1 * -414757417 + _secretKey[248];
			int num145 = p1 << 13;
			uint num146 = (uint)p1 >> 19;
			p1 = num145 | (int)num146;
			p1 ^= 0x589D6CF8 ^ p3;
			return p1;
		}
		case 154:
			p1 = p1 * 1625437745 + _secretKey[72] + p3;
			return p1;
		case 155:
		{
			p1 = p1 * 1500723835 + _secretKey[247];
			int num143 = p1 << 17;
			uint num144 = (uint)p1 >> 15;
			p1 = num143 | (int)num144;
			p1 ^= -81016400 ^ p3;
			return p1;
		}
		case 156:
		{
			p1 = p1 * -939493617 + _secretKey[252];
			int num141 = p1 << 23;
			uint num142 = (uint)p1 >> 9;
			p1 = num141 | (int)num142;
			p1 ^= -1187848798 ^ p3;
			return p1;
		}
		case 157:
		{
			p1 += 605454035 + _secretKey[108];
			p1 ^= 0x46AFA5AE ^ p3;
			int num139 = p1 << 16;
			uint num140 = (uint)p1 >> 16;
			p1 = num139 | (int)num140;
			return p1;
		}
		case 158:
		{
			p1 += 2112611413 + _secretKey[235];
			p1 ^= -451761745 ^ p3;
			int num137 = p1 << 1;
			uint num138 = (uint)p1 >> 31;
			p1 = num137 | (int)num138;
			return p1;
		}
		case 159:
			p1 = ((p1 ^ _secretKey[229]) + p3) ^ 0x62FC395A;
			return p1;
		case 160:
		{
			p1 = p1 * 1280312911 + _secretKey[111];
			int num135 = p1 << 31;
			uint num136 = (uint)p1 >> 1;
			p1 = num135 | (int)num136;
			p1 ^= -431219573 ^ p3;
			return p1;
		}
		case 161:
		{
			p1 ^= 0x62E151D5 ^ p3;
			p1 = p1 * 642349663 + _secretKey[198];
			int num133 = p1 << 28;
			uint num134 = (uint)p1 >> 4;
			p1 = num133 | (int)num134;
			return p1;
		}
		case 162:
		{
			p1 += -1278798944 + _secretKey[72];
			int num131 = p1 << 20;
			uint num132 = (uint)p1 >> 12;
			p1 = num131 | (int)num132;
			p1 ^= 0x2451BB54 ^ p3;
			return p1;
		}
		case 163:
		{
			p1 = p1 * -1217570675 + _secretKey[57];
			p1 ^= -1055021038 ^ p3;
			int num129 = p1 << 26;
			uint num130 = (uint)p1 >> 6;
			p1 = num129 | (int)num130;
			return p1;
		}
		case 164:
		{
			p1 = p1 * 1129428085 + _secretKey[225];
			p1 ^= 0x52CF29A3 ^ p3;
			int num127 = p1 << 7;
			uint num128 = (uint)p1 >> 25;
			p1 = num127 | (int)num128;
			return p1;
		}
		case 165:
		{
			p1 ^= 0x12F4F61D ^ p3;
			p1 += -1939584600 + _secretKey[124];
			int num125 = p1 << 1;
			uint num126 = (uint)p1 >> 31;
			p1 = num125 | (int)num126;
			return p1;
		}
		case 166:
		{
			p1 = p1 * 601748357 + _secretKey[184];
			p1 ^= 0x7A0BC1E0 ^ p3;
			int num123 = p1 << 14;
			uint num124 = (uint)p1 >> 18;
			p1 = num123 | (int)num124;
			return p1;
		}
		case 167:
			p1 = ((p1 ^ _secretKey[114]) + p3) ^ -312123044;
			return p1;
		case 168:
		{
			p1 += 1897551751 + _secretKey[139];
			p1 ^= -1299860280 ^ p3;
			int num121 = p1 << 1;
			uint num122 = (uint)p1 >> 31;
			p1 = num121 | (int)num122;
			return p1;
		}
		case 169:
		{
			int num119 = p1 << 15;
			uint num120 = (uint)p1 >> 17;
			p1 = (int)(((uint)num119 | num120) ^ (uint)_secretKey[10]) + p3;
			return p1;
		}
		case 170:
			p1 = p1 * -1716044921 + _secretKey[60] + p3;
			return p1;
		case 171:
		{
			p1 ^= 0x30EEC0EE ^ p3;
			p1 = p1 * 1295924473 + _secretKey[242];
			int num117 = p1 << 21;
			uint num118 = (uint)p1 >> 11;
			p1 = num117 | (int)num118;
			return p1;
		}
		case 172:
			p1 = ((p1 ^ _secretKey[89]) + p3) ^ 0x36E71DAC;
			return p1;
		case 173:
			p1 = ((p1 + _secretKey[82]) ^ p3) + -1261901861;
			return p1;
		case 174:
		{
			p1 = p1 * 1029416329 + _secretKey[42];
			int num115 = p1 << 1;
			uint num116 = (uint)p1 >> 31;
			p1 = num115 | (int)num116;
			p1 ^= -1758870671 ^ p3;
			return p1;
		}
		case 175:
		{
			p1 ^= -99371457 ^ p3;
			p1 += 1254595032 + _secretKey[10];
			int num113 = p1 << 14;
			uint num114 = (uint)p1 >> 18;
			p1 = num113 | (int)num114;
			return p1;
		}
		case 176:
		{
			p1 += 1901168605 + _secretKey[131];
			p1 ^= -2036462975 ^ p3;
			int num111 = p1;
			uint num112 = (uint)p1;
			p1 = num111 | (int)num112;
			return p1;
		}
		case 177:
		{
			p1 = p1 * 383500913 + _secretKey[29];
			int num109 = p1 << 29;
			uint num110 = (uint)p1 >> 3;
			p1 = num109 | (int)num110;
			p1 ^= -805817000 ^ p3;
			return p1;
		}
		case 178:
		{
			p1 += 28490730 + _secretKey[13];
			p1 ^= 0x2D7405EB ^ p3;
			int num107 = p1 << 12;
			uint num108 = (uint)p1 >> 20;
			p1 = num107 | (int)num108;
			return p1;
		}
		case 179:
		{
			p1 ^= 0x6C013972 ^ p3;
			p1 += -41308497 + _secretKey[85];
			int num105 = p1 << 24;
			uint num106 = (uint)p1 >> 8;
			p1 = num105 | (int)num106;
			return p1;
		}
		case 180:
			p1 = ((p1 ^ _secretKey[231]) + p3) ^ 0x5D337070;
			return p1;
		case 181:
		{
			p1 += -542613261 + _secretKey[75];
			int num103 = p1 << 23;
			uint num104 = (uint)p1 >> 9;
			p1 = num103 | (int)num104;
			p1 ^= -1148350591 ^ p3;
			return p1;
		}
		case 182:
		{
			p1 += 1462569147 + _secretKey[135];
			p1 ^= 0x6DD636BF ^ p3;
			int num101 = p1 << 19;
			uint num102 = (uint)p1 >> 13;
			p1 = num101 | (int)num102;
			return p1;
		}
		case 183:
		{
			p1 = p1 * 934570325 + _secretKey[15];
			p1 ^= -159244912 ^ p3;
			int num99 = p1 << 8;
			uint num100 = (uint)p1 >> 24;
			p1 = num99 | (int)num100;
			return p1;
		}
		case 184:
		{
			int num97 = p1 << 5;
			uint num98 = (uint)p1 >> 27;
			p1 = (int)(((uint)num97 | num98) ^ (uint)_secretKey[230]) + p3;
			return p1;
		}
		case 185:
		{
			p1 += 45305078 + _secretKey[119];
			int num95 = p1 << 5;
			uint num96 = (uint)p1 >> 27;
			p1 = num95 | (int)num96;
			p1 ^= 0x489FBDD0 ^ p3;
			return p1;
		}
		case 186:
		{
			p1 += 148564506 + _secretKey[160];
			p1 ^= 0x21CD427E ^ p3;
			int num93 = p1;
			uint num94 = (uint)p1;
			p1 = num93 | (int)num94;
			return p1;
		}
		case 187:
		{
			int num91 = p1 << 21;
			uint num92 = (uint)p1 >> 11;
			p1 = (int)(((uint)num91 | num92) ^ (uint)_secretKey[242]) + p3;
			return p1;
		}
		case 188:
		{
			p1 = p1 * -1881635163 + _secretKey[30];
			int num89 = p1;
			uint num90 = (uint)p1;
			p1 = num89 | (int)num90;
			p1 ^= 0x2B878960 ^ p3;
			return p1;
		}
		case 189:
		{
			int num87 = p1 << 18;
			uint num88 = (uint)p1 >> 14;
			p1 = (int)(((uint)num87 | num88) ^ (uint)_secretKey[93]) + p3;
			return p1;
		}
		case 190:
		{
			int num85 = p1 << 29;
			uint num86 = (uint)p1 >> 3;
			p1 = (int)(((uint)num85 | num86) ^ (uint)_secretKey[69]) + p3;
			return p1;
		}
		case 191:
		{
			p1 ^= 0x57DD0C53 ^ p3;
			p1 = p1 * 1888537457 + _secretKey[153];
			int num83 = p1 << 14;
			uint num84 = (uint)p1 >> 18;
			p1 = num83 | (int)num84;
			return p1;
		}
		case 192:
			p1 = ((p1 + _secretKey[170]) ^ p3) + 1345231273;
			return p1;
		case 193:
		{
			int num81 = p1 << 28;
			uint num82 = (uint)p1 >> 4;
			p1 = (int)(((uint)num81 | num82) ^ (uint)_secretKey[138]) + p3;
			return p1;
		}
		case 194:
		{
			p1 += -1649692985 + _secretKey[138];
			int num79 = p1 << 2;
			uint num80 = (uint)p1 >> 30;
			p1 = num79 | (int)num80;
			p1 ^= -1086752221 ^ p3;
			return p1;
		}
		case 195:
		{
			p1 ^= 0xCE5661E ^ p3;
			p1 = p1 * 198928957 + _secretKey[23];
			int num77 = p1 << 5;
			uint num78 = (uint)p1 >> 27;
			p1 = num77 | (int)num78;
			return p1;
		}
		case 196:
		{
			p1 ^= 0x677B2A8E ^ p3;
			p1 += -922639548 + _secretKey[211];
			int num75 = p1 << 25;
			uint num76 = (uint)p1 >> 7;
			p1 = num75 | (int)num76;
			return p1;
		}
		case 197:
		{
			p1 ^= -1590872932 ^ p3;
			p1 += -1729078426 + _secretKey[124];
			int num73 = p1;
			uint num74 = (uint)p1;
			p1 = num73 | (int)num74;
			return p1;
		}
		case 198:
		{
			p1 += -2086916257 + _secretKey[135];
			p1 ^= 0x7D3FBC93 ^ p3;
			int num71 = p1 << 13;
			uint num72 = (uint)p1 >> 19;
			p1 = num71 | (int)num72;
			return p1;
		}
		case 199:
			p1 = ((p1 ^ _secretKey[133]) + p3) ^ -1188487898;
			return p1;
		case 200:
			p1 = p1 * -165216181 + _secretKey[162] + p3;
			return p1;
		case 201:
		{
			p1 ^= 0x7C6F8472 ^ p3;
			p1 += -1882888353 + _secretKey[153];
			int num69 = p1 << 11;
			uint num70 = (uint)p1 >> 21;
			p1 = num69 | (int)num70;
			return p1;
		}
		case 202:
		{
			p1 = p1 * -1941291837 + _secretKey[58];
			int num67 = p1 << 22;
			uint num68 = (uint)p1 >> 10;
			p1 = num67 | (int)num68;
			p1 ^= -1855365205 ^ p3;
			return p1;
		}
		case 203:
			p1 = p1 * 2036569383 + _secretKey[66] + p3;
			return p1;
		case 204:
		{
			p1 = p1 * 795577849 + _secretKey[206];
			p1 ^= 0x637AC0C3 ^ p3;
			int num65 = p1;
			uint num66 = (uint)p1;
			p1 = num65 | (int)num66;
			return p1;
		}
		case 205:
			p1 = p1 * -1063887357 + _secretKey[169] + p3;
			return p1;
		case 206:
		{
			p1 ^= -387621173 ^ p3;
			p1 = p1 * 413706907 + _secretKey[143];
			int num63 = p1 << 14;
			uint num64 = (uint)p1 >> 18;
			p1 = num63 | (int)num64;
			return p1;
		}
		case 207:
			p1 = ((p1 ^ _secretKey[133]) + p3) ^ -1302837102;
			return p1;
		case 208:
		{
			p1 ^= 0x47A2F1EF ^ p3;
			p1 = p1 * -1349002009 + _secretKey[5];
			int num61 = p1 << 29;
			uint num62 = (uint)p1 >> 3;
			p1 = num61 | (int)num62;
			return p1;
		}
		case 209:
			p1 = ((p1 + _secretKey[188]) ^ p3) + -1698116194;
			return p1;
		case 210:
		{
			p1 ^= 0x38F8C67E ^ p3;
			p1 += -5412811 + _secretKey[40];
			int num59 = p1 << 3;
			uint num60 = (uint)p1 >> 29;
			p1 = num59 | (int)num60;
			return p1;
		}
		case 211:
		{
			p1 = p1 * 1209501053 + _secretKey[206];
			p1 ^= -261186202 ^ p3;
			int num57 = p1 << 16;
			uint num58 = (uint)p1 >> 16;
			p1 = num57 | (int)num58;
			return p1;
		}
		case 212:
			p1 = ((p1 ^ _secretKey[215]) + p3) ^ 0x56803EDF;
			return p1;
		case 213:
			p1 = ((p1 + _secretKey[248]) ^ p3) + -48271475;
			return p1;
		case 214:
		{
			p1 = p1 * -685299407 + _secretKey[72];
			int num55 = p1 << 31;
			uint num56 = (uint)p1 >> 1;
			p1 = num55 | (int)num56;
			p1 ^= 0x10BB357B ^ p3;
			return p1;
		}
		case 215:
		{
			p1 = p1 * 1188587057 + _secretKey[176];
			int num53 = p1 << 17;
			uint num54 = (uint)p1 >> 15;
			p1 = num53 | (int)num54;
			p1 ^= -1507466225 ^ p3;
			return p1;
		}
		case 216:
		{
			int num51 = p1 << 23;
			uint num52 = (uint)p1 >> 9;
			p1 = (int)(((uint)num51 | num52) ^ (uint)_secretKey[162]) + p3;
			return p1;
		}
		case 217:
			p1 = ((p1 ^ _secretKey[108]) + p3) ^ -1329546797;
			return p1;
		case 218:
		{
			p1 ^= 0x32746930 ^ p3;
			p1 += 1710889501 + _secretKey[85];
			int num49 = p1 << 11;
			uint num50 = (uint)p1 >> 21;
			p1 = num49 | (int)num50;
			return p1;
		}
		case 219:
			p1 = ((p1 ^ _secretKey[127]) + p3) ^ -339712479;
			return p1;
		case 220:
		{
			p1 ^= -1008587035 ^ p3;
			p1 += -308188673 + _secretKey[78];
			int num47 = p1 << 15;
			uint num48 = (uint)p1 >> 17;
			p1 = num47 | (int)num48;
			return p1;
		}
		case 221:
			p1 = p1 * -2016434293 + _secretKey[111] + p3;
			return p1;
		case 222:
			p1 = p1 * -491329185 + _secretKey[198] + p3;
			return p1;
		case 223:
			p1 = ((p1 + _secretKey[160]) ^ p3) + -449129672;
			return p1;
		case 224:
		{
			p1 = p1 * -86469931 + _secretKey[84];
			p1 ^= -180027834 ^ p3;
			int num45 = p1 << 12;
			uint num46 = (uint)p1 >> 20;
			p1 = num45 | (int)num46;
			return p1;
		}
		case 225:
			p1 = ((p1 ^ _secretKey[58]) + p3) ^ 0x38631B12;
			return p1;
		case 226:
		{
			p1 += 694016884 + _secretKey[225];
			int num43 = p1 << 3;
			uint num44 = (uint)p1 >> 29;
			p1 = num43 | (int)num44;
			p1 ^= 0x50865707 ^ p3;
			return p1;
		}
		case 227:
		{
			p1 += -870643939 + _secretKey[168];
			int num41 = p1 << 28;
			uint num42 = (uint)p1 >> 4;
			p1 = num41 | (int)num42;
			p1 ^= 0x6426A001 ^ p3;
			return p1;
		}
		case 228:
		{
			int num39 = p1 << 4;
			uint num40 = (uint)p1 >> 28;
			p1 = (int)(((uint)num39 | num40) ^ (uint)_secretKey[184]) + p3;
			return p1;
		}
		case 229:
		{
			p1 += 1785715822 + _secretKey[199];
			int num37 = p1 << 28;
			uint num38 = (uint)p1 >> 4;
			p1 = num37 | (int)num38;
			p1 ^= -1727043214 ^ p3;
			return p1;
		}
		case 230:
			p1 = ((p1 ^ _secretKey[139]) + p3) ^ -1277148537;
			return p1;
		case 231:
		{
			p1 = p1 * 1298248033 + _secretKey[226];
			p1 ^= 0x73AF61CF ^ p3;
			int num35 = p1 << 10;
			uint num36 = (uint)p1 >> 22;
			p1 = num35 | (int)num36;
			return p1;
		}
		case 232:
		{
			p1 ^= -879839609 ^ p3;
			p1 = p1 * 1286764861 + _secretKey[171];
			int num33 = p1 << 14;
			uint num34 = (uint)p1 >> 18;
			p1 = num33 | (int)num34;
			return p1;
		}
		case 233:
			p1 = ((p1 + _secretKey[181]) ^ p3) + 328489970;
			return p1;
		case 234:
			p1 = p1 * -1393808723 + _secretKey[89] + p3;
			return p1;
		case 235:
		{
			p1 ^= 0x4CE3D6DB ^ p3;
			p1 += -1977097134 + _secretKey[203];
			int num31 = p1 << 8;
			uint num32 = (uint)p1 >> 24;
			p1 = num31 | (int)num32;
			return p1;
		}
		case 236:
			p1 = ((p1 + _secretKey[113]) ^ p3) + 1890859361;
			return p1;
		case 237:
		{
			p1 += 1045620543 + _secretKey[216];
			int num29 = p1 << 10;
			uint num30 = (uint)p1 >> 22;
			p1 = num29 | (int)num30;
			p1 ^= 0x557F69CE ^ p3;
			return p1;
		}
		case 238:
		{
			p1 += -1706485027 + _secretKey[131];
			p1 ^= 0x5EDA0181 ^ p3;
			int num27 = p1;
			uint num28 = (uint)p1;
			p1 = num27 | (int)num28;
			return p1;
		}
		case 239:
		{
			p1 += 1271081841 + _secretKey[29];
			p1 ^= 0x429E4A3D ^ p3;
			int num25 = p1 << 24;
			uint num26 = (uint)p1 >> 8;
			p1 = num25 | (int)num26;
			return p1;
		}
		case 240:
		{
			p1 ^= -842525462 ^ p3;
			p1 = p1 * 1426591501 + _secretKey[235];
			int num23 = p1 << 12;
			uint num24 = (uint)p1 >> 20;
			p1 = num23 | (int)num24;
			return p1;
		}
		case 241:
			p1 = ((p1 + _secretKey[175]) ^ p3) + 1030822002;
			return p1;
		case 242:
		{
			p1 = p1 * 1176352505 + _secretKey[57];
			int num21 = p1 << 16;
			uint num22 = (uint)p1 >> 16;
			p1 = num21 | (int)num22;
			p1 ^= 0x3064F2E7 ^ p3;
			return p1;
		}
		case 243:
		{
			p1 += 656680947 + _secretKey[75];
			int num19 = p1 << 23;
			uint num20 = (uint)p1 >> 9;
			p1 = num19 | (int)num20;
			p1 ^= -1258702719 ^ p3;
			return p1;
		}
		case 244:
		{
			p1 ^= 0x569A5BB ^ p3;
			p1 = p1 * -1741148537 + _secretKey[191];
			int num17 = p1 << 19;
			uint num18 = (uint)p1 >> 13;
			p1 = num17 | (int)num18;
			return p1;
		}
		case 245:
		{
			p1 += -532913580 + _secretKey[15];
			int num15 = p1 << 16;
			uint num16 = (uint)p1 >> 16;
			p1 = num15 | (int)num16;
			p1 ^= 0x5ED4688 ^ p3;
			return p1;
		}
		case 246:
		{
			p1 = p1 * 1306804229 + _secretKey[230];
			p1 ^= 0x57B6D078 ^ p3;
			int num13 = p1 << 22;
			uint num14 = (uint)p1 >> 10;
			p1 = num13 | (int)num14;
			return p1;
		}
		case 247:
		{
			p1 ^= 0x73B5FAC5 ^ p3;
			p1 = p1 * -939631919 + _secretKey[15];
			int num11 = p1 << 26;
			uint num12 = (uint)p1 >> 6;
			p1 = num11 | (int)num12;
			return p1;
		}
		case 248:
		{
			p1 += 883137918 + _secretKey[96];
			int num9 = p1 << 18;
			uint num10 = (uint)p1 >> 14;
			p1 = num9 | (int)num10;
			p1 ^= 0x79E59D55 ^ p3;
			return p1;
		}
		case 249:
		{
			int num7 = p1 << 13;
			uint num8 = (uint)p1 >> 19;
			p1 = (int)(((uint)num7 | num8) ^ (uint)_secretKey[165]) + p3;
			return p1;
		}
		case 250:
			p1 = ((p1 + _secretKey[96]) ^ p3) + -394947456;
			return p1;
		case 251:
		{
			int num5 = p1 << 18;
			uint num6 = (uint)p1 >> 14;
			p1 = (int)(((uint)num5 | num6) ^ (uint)_secretKey[93]) + p3;
			return p1;
		}
		case 252:
			p1 = ((p1 + _secretKey[69]) ^ p3) + 1917332797;
			return p1;
		case 253:
		{
			p1 += 1006809939 + _secretKey[113];
			p1 ^= -1509317223 ^ p3;
			int num3 = p1 << 14;
			uint num4 = (uint)p1 >> 18;
			p1 = num3 | (int)num4;
			return p1;
		}
		case 254:
		{
			int num = p1 << 9;
			uint num2 = (uint)p1 >> 23;
			p1 = (int)(((uint)num | num2) ^ (uint)_secretKey[170]) + p3;
			return p1;
		}
		case 255:
			p1 = ((p1 + _secretKey[138]) ^ p3) + 683715132;
			return p1;
		default:
			throw new Exception($"Invalid opCode:{p2}");
		}
	}

	private int ExecuteDecrypt(int p1, int p2, int p3)
	{
		switch (p2)
		{
		case 0:
			p1 = (p1 - _secretKey[84] - p3) * -1954824987;
			return p1;
		case 1:
		{
			p1 ^= 0x6C536C05 ^ p3;
			int num398 = p1 >>> 4;
			uint num399 = (uint)(p1 << 28);
			p1 = num398 | (int)num399;
			p1 = (p1 - _secretKey[136]) * -2114748303;
			return p1;
		}
		case 2:
		{
			int num396 = p1 >>> 5;
			uint num397 = (uint)(p1 << 27);
			p1 = num396 | (int)num397;
			p1 ^= -1498541961 ^ p3;
			p1 = (p1 - _secretKey[246]) * -203485751;
			return p1;
		}
		case 3:
		{
			p1 ^= 0x1C0C97E ^ p3;
			int num394 = p1;
			uint num395 = (uint)p1;
			p1 = num394 | (int)num395;
			p1 -= -1207833585 + _secretKey[26];
			return p1;
		}
		case 4:
		{
			int num391 = (p1 - p3) ^ _secretKey[85];
			uint num392 = (uint)num391 >> 18;
			uint num393 = (uint)(num391 << 14);
			p1 = (int)(num392 | num393);
			return p1;
		}
		case 5:
		{
			int num389 = p1;
			uint num390 = (uint)p1;
			p1 = num389 | (int)num390;
			p1 ^= 0x5228B1E ^ p3;
			p1 = (p1 - _secretKey[165]) * -327424699;
			return p1;
		}
		case 6:
		{
			p1 ^= -1262500500 ^ p3;
			int num387 = p1 >>> 29;
			uint num388 = (uint)(p1 << 3);
			p1 = num387 | (int)num388;
			p1 -= -1856354856 + _secretKey[178];
			return p1;
		}
		case 7:
			p1 = ((p1 ^ 0x27AA2F45) - p3) ^ _secretKey[53];
			return p1;
		case 8:
		{
			int num385 = p1 >>> 16;
			uint num386 = (uint)(p1 << 16);
			p1 = num385 | (int)num386;
			p1 = (p1 - _secretKey[206]) * -1476140375;
			p1 ^= -1044567439 ^ p3;
			return p1;
		}
		case 9:
			p1 = (p1 - _secretKey[196] - p3) * 2125307395;
			return p1;
		case 10:
		{
			int num383 = p1 >>> 10;
			uint num384 = (uint)(p1 << 22);
			p1 = num383 | (int)num384;
			p1 -= -1035239660 + _secretKey[199];
			p1 ^= -755609206 ^ p3;
			return p1;
		}
		case 11:
			p1 = ((p1 - -1177184477) ^ p3) - _secretKey[89];
			return p1;
		case 12:
		{
			int num380 = (p1 - p3) ^ _secretKey[23];
			uint num381 = (uint)num380 >> 29;
			uint num382 = (uint)(num380 << 3);
			p1 = (int)(num381 | num382);
			return p1;
		}
		case 13:
		{
			int num378 = p1 >>> 19;
			uint num379 = (uint)(p1 << 13);
			p1 = num378 | (int)num379;
			p1 = (p1 - _secretKey[68]) * 1170138479;
			p1 ^= -1510419150 ^ p3;
			return p1;
		}
		case 14:
		{
			p1 ^= -1134639492 ^ p3;
			int num376 = p1 >>> 6;
			uint num377 = (uint)(p1 << 26);
			p1 = num376 | (int)num377;
			p1 = (p1 - _secretKey[156]) * 275824265;
			return p1;
		}
		case 15:
		{
			int num373 = (p1 - p3) ^ _secretKey[95];
			uint num374 = (uint)num373 >> 7;
			uint num375 = (uint)(num373 << 25);
			p1 = (int)(num374 | num375);
			return p1;
		}
		case 16:
		{
			int num371 = p1 >>> 6;
			uint num372 = (uint)(p1 << 26);
			p1 = num371 | (int)num372;
			p1 = (p1 - _secretKey[79]) * 1552472901;
			p1 ^= -759315565 ^ p3;
			return p1;
		}
		case 17:
		{
			p1 ^= -3885258 ^ p3;
			int num369 = p1 >>> 2;
			uint num370 = (uint)(p1 << 30);
			p1 = num369 | (int)num370;
			p1 = (p1 - _secretKey[75]) * -1943909725;
			return p1;
		}
		case 18:
		{
			int num367 = p1 >>> 9;
			uint num368 = (uint)(p1 << 23);
			p1 = num367 | (int)num368;
			p1 ^= 0x47FABA0B ^ p3;
			p1 = (p1 - _secretKey[153]) * 1985974175;
			return p1;
		}
		case 19:
		{
			p1 ^= 0x2F40B213 ^ p3;
			int num365 = p1 >>> 11;
			uint num366 = (uint)(p1 << 21);
			p1 = num365 | (int)num366;
			p1 = (p1 - _secretKey[86]) * 1412922099;
			return p1;
		}
		case 20:
			p1 = ((p1 - -512520382) ^ p3) - _secretKey[194];
			return p1;
		case 21:
			p1 = ((p1 ^ -1864951858) - p3) ^ _secretKey[195];
			return p1;
		case 22:
		{
			int num362 = (p1 - p3) ^ _secretKey[2];
			uint num363 = (uint)num362 >> 15;
			uint num364 = (uint)(num362 << 17);
			p1 = (int)(num363 | num364);
			return p1;
		}
		case 23:
			p1 = (p1 - _secretKey[203] - p3) * 891162519;
			return p1;
		case 24:
			p1 = ((p1 - 2026667919) ^ p3) - _secretKey[110];
			return p1;
		case 25:
		{
			int num360 = p1 >>> 15;
			uint num361 = (uint)(p1 << 17);
			p1 = num360 | (int)num361;
			p1 ^= 0x176842D5 ^ p3;
			p1 -= 848657810 + _secretKey[133];
			return p1;
		}
		case 26:
		{
			int num357 = (p1 - p3) ^ _secretKey[93];
			uint num358 = (uint)num357 >> 5;
			uint num359 = (uint)(num357 << 27);
			p1 = (int)(num358 | num359);
			return p1;
		}
		case 27:
		{
			int num355 = p1 >>> 30;
			uint num356 = (uint)(p1 << 2);
			p1 = num355 | (int)num356;
			p1 -= 1284012732 + _secretKey[58];
			p1 ^= 0x4D2AFA9E ^ p3;
			return p1;
		}
		case 28:
		{
			int num353 = p1 >>> 29;
			uint num354 = (uint)(p1 << 3);
			p1 = num353 | (int)num354;
			p1 = (p1 - _secretKey[138]) * -708470805;
			p1 ^= -1438081752 ^ p3;
			return p1;
		}
		case 29:
		{
			int num350 = (p1 - p3) ^ _secretKey[240];
			uint num351 = (uint)num350 >> 6;
			uint num352 = (uint)(num350 << 26);
			p1 = (int)(num351 | num352);
			return p1;
		}
		case 30:
		{
			p1 ^= 0x5F0B948D ^ p3;
			int num348 = p1 >>> 24;
			uint num349 = (uint)(p1 << 8);
			p1 = num348 | (int)num349;
			p1 = (p1 - _secretKey[215]) * 1857241631;
			return p1;
		}
		case 31:
		{
			int num345 = (p1 - p3) ^ _secretKey[49];
			uint num346 = (uint)num345 >> 19;
			uint num347 = (uint)(num345 << 13);
			p1 = (int)(num346 | num347);
			return p1;
		}
		case 32:
		{
			int num343 = p1 >>> 17;
			uint num344 = (uint)(p1 << 15);
			p1 = num343 | (int)num344;
			p1 -= -1038657413 + _secretKey[247];
			p1 ^= 0xD7B6F1F ^ p3;
			return p1;
		}
		case 33:
		{
			int num341 = p1 >>> 23;
			uint num342 = (uint)(p1 << 9);
			p1 = num341 | (int)num342;
			p1 -= 459902223 + _secretKey[252];
			p1 ^= -484591087 ^ p3;
			return p1;
		}
		case 34:
		{
			int num339 = p1 >>> 14;
			uint num340 = (uint)(p1 << 18);
			p1 = num339 | (int)num340;
			p1 ^= 0x46B64B6C ^ p3;
			p1 = (p1 - _secretKey[211]) * 1159592341;
			return p1;
		}
		case 35:
		{
			int num337 = p1 >>> 15;
			uint num338 = (uint)(p1 << 17);
			p1 = num337 | (int)num338;
			p1 -= -283413931 + _secretKey[235];
			p1 ^= 0x62D53F1D ^ p3;
			return p1;
		}
		case 36:
			p1 = ((p1 ^ -1892941953) - p3) ^ _secretKey[90];
			return p1;
		case 37:
		{
			int num335 = p1 >>> 31;
			uint num336 = (uint)(p1 << 1);
			p1 = num335 | (int)num336;
			p1 = (p1 - _secretKey[111]) * -674216273;
			p1 ^= -1297440001 ^ p3;
			return p1;
		}
		case 38:
		{
			p1 ^= 0x50A78FC6 ^ p3;
			int num333 = p1 >>> 31;
			uint num334 = (uint)(p1 << 1);
			p1 = num333 | (int)num334;
			p1 = (p1 - _secretKey[213]) * 803536783;
			return p1;
		}
		case 39:
		{
			int num331 = p1 >>> 20;
			uint num332 = (uint)(p1 << 12);
			p1 = num331 | (int)num332;
			p1 -= 873171360 + _secretKey[72];
			p1 ^= -934836680 ^ p3;
			return p1;
		}
		case 40:
		{
			int num329 = p1 >>> 18;
			uint num330 = (uint)(p1 << 14);
			p1 = num329 | (int)num330;
			p1 ^= -28088263 ^ p3;
			p1 = (p1 - _secretKey[140]) * 1881436791;
			return p1;
		}
		case 41:
		{
			p1 ^= -312111197 ^ p3;
			int num327 = p1 >>> 1;
			uint num328 = (uint)(p1 << 31);
			p1 = num327 | (int)num328;
			p1 -= 969234286 + _secretKey[116];
			return p1;
		}
		case 42:
			p1 = (p1 - _secretKey[29] - p3) * 2102789665;
			return p1;
		case 43:
		{
			int num324 = (p1 - p3) ^ _secretKey[1];
			uint num325 = (uint)num324 >> 28;
			uint num326 = (uint)(num324 << 4);
			p1 = (int)(num325 | num326);
			return p1;
		}
		case 44:
		{
			int num321 = (p1 - p3) ^ _secretKey[184];
			uint num322 = (uint)num321 >> 4;
			uint num323 = (uint)(num321 << 28);
			p1 = (int)(num322 | num323);
			return p1;
		}
		case 45:
		{
			int num319 = p1 >>> 18;
			uint num320 = (uint)(p1 << 14);
			p1 = num319 | (int)num320;
			p1 ^= 0x3FA9575C ^ p3;
			p1 = (p1 - _secretKey[199]) * 85627791;
			return p1;
		}
		case 46:
		{
			int num317 = p1 >>> 1;
			uint num318 = (uint)(p1 << 31);
			p1 = num317 | (int)num318;
			p1 = (p1 - _secretKey[200]) * 1138735395;
			p1 ^= 0xBB27987 ^ p3;
			return p1;
		}
		case 47:
		{
			int num315 = p1 >>> 7;
			uint num316 = (uint)(p1 << 25);
			p1 = num315 | (int)num316;
			p1 ^= -1964107221 ^ p3;
			p1 = (p1 - _secretKey[10]) * -1413533649;
			return p1;
		}
		case 48:
		{
			int num313 = p1 >>> 18;
			uint num314 = (uint)(p1 << 14);
			p1 = num313 | (int)num314;
			p1 ^= -38668552 ^ p3;
			p1 = (p1 - _secretKey[238]) * 665251331;
			return p1;
		}
		case 49:
			p1 = (p1 - _secretKey[172] - p3) * -818173423;
			return p1;
		case 50:
		{
			int num311 = p1 >>> 11;
			uint num312 = (uint)(p1 << 21);
			p1 = num311 | (int)num312;
			p1 ^= -2098495662 ^ p3;
			p1 -= 1412414820 + _secretKey[219];
			return p1;
		}
		case 51:
		{
			int num308 = (p1 - p3) ^ _secretKey[97];
			uint num309 = (uint)num308 >> 10;
			uint num310 = (uint)(num308 << 22);
			p1 = (int)(num309 | num310);
			return p1;
		}
		case 52:
		{
			p1 ^= -21948406 ^ p3;
			int num306 = p1 >>> 24;
			uint num307 = (uint)(p1 << 8);
			p1 = num306 | (int)num307;
			p1 = (p1 - _secretKey[63]) * -99761833;
			return p1;
		}
		case 53:
		{
			int num303 = (p1 - p3) ^ _secretKey[221];
			uint num304 = (uint)num303 >> 7;
			uint num305 = (uint)(num303 << 25);
			p1 = (int)(num304 | num305);
			return p1;
		}
		case 54:
			p1 = (p1 - _secretKey[96] - p3) * -2034360447;
			return p1;
		case 55:
		{
			p1 ^= -1022882984 ^ p3;
			int num301 = p1 >>> 29;
			uint num302 = (uint)(p1 << 3);
			p1 = num301 | (int)num302;
			p1 = (p1 - _secretKey[29]) * -899658607;
			return p1;
		}
		case 56:
		{
			int num299 = p1 >>> 12;
			uint num300 = (uint)(p1 << 20);
			p1 = num299 | (int)num300;
			p1 = (p1 - _secretKey[235]) * 340919493;
			p1 ^= 0x7E7C55EA ^ p3;
			return p1;
		}
		case 57:
		{
			p1 ^= -720824840 ^ p3;
			int num297 = p1 >>> 21;
			uint num298 = (uint)(p1 << 11);
			p1 = num297 | (int)num298;
			p1 -= -503448718 + _secretKey[175];
			return p1;
		}
		case 58:
			p1 = (p1 - _secretKey[231] - p3) * 913639057;
			return p1;
		case 59:
		{
			int num294 = (p1 - p3) ^ _secretKey[75];
			uint num295 = (uint)num294 >> 19;
			uint num296 = (uint)(num294 << 13);
			p1 = (int)(num295 | num296);
			return p1;
		}
		case 60:
		{
			p1 ^= 0x54AED587 ^ p3;
			int num292 = p1 >>> 27;
			uint num293 = (uint)(p1 << 5);
			p1 = num292 | (int)num293;
			p1 = (p1 - _secretKey[171]) * 238093953;
			return p1;
		}
		case 61:
		{
			int num290 = p1 >>> 15;
			uint num291 = (uint)(p1 << 17);
			p1 = num290 | (int)num291;
			p1 = (p1 - _secretKey[84]) * -2096065051;
			p1 ^= 0x516F5E53 ^ p3;
			return p1;
		}
		case 62:
		{
			int num288 = p1 >>> 6;
			uint num289 = (uint)(p1 << 26);
			p1 = num288 | (int)num289;
			p1 ^= -1974823163 ^ p3;
			p1 = (p1 - _secretKey[132]) * 303900345;
			return p1;
		}
		case 63:
		{
			int num285 = (p1 - p3) ^ _secretKey[119];
			uint num286 = (uint)num285 >> 22;
			uint num287 = (uint)(num285 << 10);
			p1 = (int)(num286 | num287);
			return p1;
		}
		case 64:
			p1 = ((p1 ^ 0x4B3DE3D0) - p3) ^ _secretKey[15];
			return p1;
		case 65:
			p1 = ((p1 - 1780280992) ^ p3) - _secretKey[126];
			return p1;
		case 66:
		{
			int num283 = p1 >>> 13;
			uint num284 = (uint)(p1 << 19);
			p1 = num283 | (int)num284;
			p1 ^= -1198162446 ^ p3;
			p1 = (p1 - _secretKey[85]) * 1314512283;
			return p1;
		}
		case 67:
			p1 = (p1 - _secretKey[128] - p3) * 463417823;
			return p1;
		case 68:
		{
			int num280 = (p1 - p3) ^ _secretKey[178];
			uint num281 = (uint)num280 >> 24;
			uint num282 = (uint)(num280 << 8);
			p1 = (int)(num281 | num282);
			return p1;
		}
		case 69:
			p1 = ((p1 ^ 0x6250426C) - p3) ^ _secretKey[61];
			return p1;
		case 70:
		{
			p1 ^= 0x329D5699 ^ p3;
			int num278 = p1 >>> 17;
			uint num279 = (uint)(p1 << 15);
			p1 = num278 | (int)num279;
			p1 = (p1 - _secretKey[83]) * 368180765;
			return p1;
		}
		case 71:
		{
			int num275 = (p1 - p3) ^ _secretKey[169];
			uint num276 = (uint)num275 >> 16;
			uint num277 = (uint)(num275 << 16);
			p1 = (int)(num276 | num277);
			return p1;
		}
		case 72:
		{
			int num273 = p1 >>> 20;
			uint num274 = (uint)(p1 << 12);
			p1 = num273 | (int)num274;
			p1 -= -2092062916 + _secretKey[138];
			p1 ^= 0x3FACC4C4 ^ p3;
			return p1;
		}
		case 73:
			p1 = (p1 - _secretKey[34] - p3) * -495145181;
			return p1;
		case 74:
		{
			p1 ^= -145743337 ^ p3;
			int num271 = p1 >>> 29;
			uint num272 = (uint)(p1 << 3);
			p1 = num271 | (int)num272;
			p1 = (p1 - _secretKey[30]) * 1735064809;
			return p1;
		}
		case 75:
		{
			p1 ^= 0x10BED2D3 ^ p3;
			int num269 = p1 >>> 4;
			uint num270 = (uint)(p1 << 28);
			p1 = num269 | (int)num270;
			p1 = (p1 - _secretKey[142]) * 442035963;
			return p1;
		}
		case 76:
			p1 = (p1 - _secretKey[156] - p3) * -971441783;
			return p1;
		case 77:
		{
			p1 ^= 0x3150155F ^ p3;
			int num267 = p1 >>> 7;
			uint num268 = (uint)(p1 << 25);
			p1 = num267 | (int)num268;
			p1 -= 314625916 + _secretKey[192];
			return p1;
		}
		case 78:
			p1 = (p1 - _secretKey[141] - p3) * -1649657957;
			return p1;
		case 79:
		{
			int num265 = p1 >>> 11;
			uint num266 = (uint)(p1 << 21);
			p1 = num265 | (int)num266;
			p1 ^= -11549173 ^ p3;
			p1 -= 1607953190 + _secretKey[133];
			return p1;
		}
		case 80:
		{
			int num263 = p1 >>> 25;
			uint num264 = (uint)(p1 << 7);
			p1 = num263 | (int)num264;
			p1 -= 687186546 + _secretKey[95];
			p1 ^= -1454482890 ^ p3;
			return p1;
		}
		case 81:
			p1 = ((p1 ^ 0x3091C9A9) - p3) ^ _secretKey[195];
			return p1;
		case 82:
		{
			p1 ^= 0xCB6DB26 ^ p3;
			int num261 = p1 >>> 19;
			uint num262 = (uint)(p1 << 13);
			p1 = num261 | (int)num262;
			p1 -= 1998643542 + _secretKey[171];
			return p1;
		}
		case 83:
		{
			p1 ^= -696314173 ^ p3;
			int num259 = p1 >>> 14;
			uint num260 = (uint)(p1 << 18);
			p1 = num259 | (int)num260;
			p1 -= 542686146 + _secretKey[249];
			return p1;
		}
		case 84:
		{
			p1 ^= 0x7137F27 ^ p3;
			int num257 = p1 >>> 9;
			uint num258 = (uint)(p1 << 23);
			p1 = num257 | (int)num258;
			p1 -= 1734820207 + _secretKey[2];
			return p1;
		}
		case 85:
			p1 = ((p1 ^ 0x5C9BBC9A) - p3) ^ _secretKey[143];
			return p1;
		case 86:
		{
			p1 ^= -1402843691 ^ p3;
			int num255 = p1 >>> 5;
			uint num256 = (uint)(p1 << 27);
			p1 = num255 | (int)num256;
			p1 -= -217984331 + _secretKey[146];
			return p1;
		}
		case 87:
			p1 = (p1 - _secretKey[5] - p3) * -814971689;
			return p1;
		case 88:
		{
			p1 ^= -2044505542 ^ p3;
			int num253 = p1 >>> 28;
			uint num254 = (uint)(p1 << 4);
			p1 = num253 | (int)num254;
			p1 = (p1 - _secretKey[158]) * 681320217;
			return p1;
		}
		case 89:
			p1 = ((p1 - -1213654475) ^ p3) - _secretKey[40];
			return p1;
		case 90:
		{
			int num251 = p1 >>> 6;
			uint num252 = (uint)(p1 << 26);
			p1 = num251 | (int)num252;
			p1 = (p1 - _secretKey[206]) * 583163349;
			p1 ^= -1886972278 ^ p3;
			return p1;
		}
		case 91:
		{
			p1 ^= -979249928 ^ p3;
			int num249 = p1 >>> 23;
			uint num250 = (uint)(p1 << 9);
			p1 = num249 | (int)num250;
			p1 -= -1724625239 + _secretKey[223];
			return p1;
		}
		case 92:
			p1 = ((p1 ^ -1104541704) - p3) ^ _secretKey[83];
			return p1;
		case 93:
			p1 = ((p1 ^ 0x128BC648) - p3) ^ _secretKey[31];
			return p1;
		case 94:
		{
			int num247 = p1 >>> 17;
			uint num248 = (uint)(p1 << 15);
			p1 = num247 | (int)num248;
			p1 = (p1 - _secretKey[176]) * 1535026385;
			p1 ^= 0x6F198F7 ^ p3;
			return p1;
		}
		case 95:
		{
			p1 ^= 0x7F29AEBD ^ p3;
			int num245 = p1 >>> 2;
			uint num246 = (uint)(p1 << 30);
			p1 = num245 | (int)num246;
			p1 = (p1 - _secretKey[87]) * 1779203413;
			return p1;
		}
		case 96:
		{
			p1 ^= 0xD71641D ^ p3;
			int num243 = p1 >>> 16;
			uint num244 = (uint)(p1 << 16);
			p1 = num243 | (int)num244;
			p1 = (p1 - _secretKey[174]) * 521638757;
			return p1;
		}
		case 97:
		{
			p1 ^= -1703839105 ^ p3;
			int num241 = p1 >>> 1;
			uint num242 = (uint)(p1 << 31);
			p1 = num241 | (int)num242;
			p1 = (p1 - _secretKey[175]) * -1131776573;
			return p1;
		}
		case 98:
		{
			int num239 = p1 >>> 15;
			uint num240 = (uint)(p1 << 17);
			p1 = num239 | (int)num240;
			p1 -= -1783079937 + _secretKey[78];
			p1 ^= -447564571 ^ p3;
			return p1;
		}
		case 99:
			p1 = ((p1 ^ -316631669) - p3) ^ _secretKey[111];
			return p1;
		case 100:
		{
			int num237 = p1 >>> 24;
			uint num238 = (uint)(p1 << 8);
			p1 = num237 | (int)num238;
			p1 = (p1 - _secretKey[252]) * 898292471;
			p1 ^= -405694625 ^ p3;
			return p1;
		}
		case 101:
		{
			int num235 = p1 >>> 6;
			uint num236 = (uint)(p1 << 26);
			p1 = num235 | (int)num236;
			p1 ^= -1551058348 ^ p3;
			p1 = (p1 - _secretKey[212]) * -22167815;
			return p1;
		}
		case 102:
			p1 = ((p1 - -853736135) ^ p3) - _secretKey[18];
			return p1;
		case 103:
			p1 = ((p1 - 1321376878) ^ p3) - _secretKey[116];
			return p1;
		case 104:
		{
			p1 ^= 0x2049A51D ^ p3;
			int num233 = p1;
			uint num234 = (uint)p1;
			p1 = num233 | (int)num234;
			p1 = (p1 - _secretKey[7]) * -1964889845;
			return p1;
		}
		case 105:
		{
			p1 ^= 0x4621A084 ^ p3;
			int num231 = p1 >>> 4;
			uint num232 = (uint)(p1 << 28);
			p1 = num231 | (int)num232;
			p1 -= -822594180 + _secretKey[1];
			return p1;
		}
		case 106:
			p1 = ((p1 - -882893600) ^ p3) - _secretKey[110];
			return p1;
		case 107:
		{
			p1 ^= -1566546809 ^ p3;
			int num229 = p1 >>> 23;
			uint num230 = (uint)(p1 << 9);
			p1 = num229 | (int)num230;
			p1 = (p1 - _secretKey[114]) * 406480373;
			return p1;
		}
		case 108:
			p1 = (p1 - _secretKey[97] - p3) * 200608377;
			return p1;
		case 109:
		{
			int num227 = p1 >>> 7;
			uint num228 = (uint)(p1 << 25);
			p1 = num227 | (int)num228;
			p1 -= 1161425930 + _secretKey[43];
			p1 ^= -72794161 ^ p3;
			return p1;
		}
		case 110:
			p1 = ((p1 - -1619543125) ^ p3) - _secretKey[238];
			return p1;
		case 111:
		{
			int num225 = p1 >>> 12;
			uint num226 = (uint)(p1 << 20);
			p1 = num225 | (int)num226;
			p1 -= -1766468683 + _secretKey[241];
			p1 ^= 0x45C3C9F2 ^ p3;
			return p1;
		}
		case 112:
		{
			int num223 = p1 >>> 11;
			uint num224 = (uint)(p1 << 21);
			p1 = num223 | (int)num224;
			p1 ^= 0x1340E252 ^ p3;
			p1 -= 251687012 + _secretKey[219];
			return p1;
		}
		case 113:
			p1 = ((p1 - -1049972438) ^ p3) - _secretKey[97];
			return p1;
		case 114:
		{
			int num221 = p1 >>> 10;
			uint num222 = (uint)(p1 << 22);
			p1 = num221 | (int)num222;
			p1 = (p1 - _secretKey[216]) * 594045631;
			p1 ^= -492239002 ^ p3;
			return p1;
		}
		case 115:
			p1 = ((p1 - -748126329) ^ p3) - _secretKey[221];
			return p1;
		case 116:
		{
			int num219 = p1 >>> 17;
			uint num220 = (uint)(p1 << 15);
			p1 = num219 | (int)num220;
			p1 ^= -5933889 ^ p3;
			p1 -= -441051263 + _secretKey[96];
			return p1;
		}
		case 117:
		{
			p1 ^= 0x206B2EEA ^ p3;
			int num217 = p1 >>> 11;
			uint num218 = (uint)(p1 << 21);
			p1 = num217 | (int)num218;
			p1 = (p1 - _secretKey[88]) * 1253478165;
			return p1;
		}
		case 118:
			p1 = (p1 - _secretKey[140] - p3) * 1897067971;
			return p1;
		case 119:
		{
			int num214 = (p1 - p3) ^ _secretKey[175];
			uint num215 = (uint)num214 >> 18;
			uint num216 = (uint)(num214 << 14);
			p1 = (int)(num215 | num216);
			return p1;
		}
		case 120:
		{
			p1 ^= 0x4D84BCE7 ^ p3;
			int num212 = p1 >>> 16;
			uint num213 = (uint)(p1 << 16);
			p1 = num212 | (int)num213;
			p1 = (p1 - _secretKey[57]) * -927555255;
			return p1;
		}
		case 121:
		{
			int num210 = p1 >>> 1;
			uint num211 = (uint)(p1 << 31);
			p1 = num210 | (int)num211;
			p1 -= 678597707 + _secretKey[119];
			p1 ^= -547380749 ^ p3;
			return p1;
		}
		case 122:
		{
			int num208 = p1 >>> 19;
			uint num209 = (uint)(p1 << 13);
			p1 = num208 | (int)num209;
			p1 = (p1 - _secretKey[191]) * -1394333385;
			p1 ^= 0x28BEEFBB ^ p3;
			return p1;
		}
		case 123:
		{
			int num205 = (p1 - p3) ^ _secretKey[15];
			uint num206 = (uint)num205 >> 20;
			uint num207 = (uint)(num205 << 12);
			p1 = (int)(num206 | num207);
			return p1;
		}
		case 124:
		{
			int num202 = (p1 - p3) ^ _secretKey[132];
			uint num203 = (uint)num202 >> 8;
			uint num204 = (uint)(num202 << 24);
			p1 = (int)(num203 | num204);
			return p1;
		}
		case 125:
			p1 = (p1 - _secretKey[120] - p3) * 412809175;
			return p1;
		case 126:
			p1 = ((p1 - -1374139785) ^ p3) - _secretKey[197];
			return p1;
		case 127:
		{
			int num199 = (p1 - p3) ^ _secretKey[26];
			uint num200 = (uint)num199 >> 15;
			uint num201 = (uint)(num199 << 17);
			p1 = (int)(num200 | num201);
			return p1;
		}
		case 128:
		{
			int num197 = p1 >>> 21;
			uint num198 = (uint)(p1 << 11);
			p1 = num197 | (int)num198;
			p1 -= 723646816 + _secretKey[146];
			p1 ^= 0x545B777E ^ p3;
			return p1;
		}
		case 129:
		{
			p1 ^= 0x7F187A80 ^ p3;
			int num195 = p1 >>> 30;
			uint num196 = (uint)(p1 << 2);
			p1 = num195 | (int)num196;
			p1 -= 1410706317 + _secretKey[165];
			return p1;
		}
		case 130:
		{
			int num193 = p1 >>> 12;
			uint num194 = (uint)(p1 << 20);
			p1 = num193 | (int)num194;
			p1 -= -483221582 + _secretKey[93];
			p1 ^= 0x4B65EFD8 ^ p3;
			return p1;
		}
		case 131:
		{
			int num191 = p1 >>> 17;
			uint num192 = (uint)(p1 << 15);
			p1 = num191 | (int)num192;
			p1 ^= 0x5B4D8553 ^ p3;
			p1 -= -1872731835 + _secretKey[53];
			return p1;
		}
		case 132:
		{
			int num189 = p1 >>> 10;
			uint num190 = (uint)(p1 << 22);
			p1 = num189 | (int)num190;
			p1 ^= 0x12475CA9 ^ p3;
			p1 -= 264114638 + _secretKey[240];
			return p1;
		}
		case 133:
		{
			p1 ^= -1266414649 ^ p3;
			int num187 = p1 >>> 20;
			uint num188 = (uint)(p1 << 12);
			p1 = num187 | (int)num188;
			p1 -= 824712252 + _secretKey[138];
			return p1;
		}
		case 134:
		{
			p1 ^= 0x7F2E3F1E ^ p3;
			int num185 = p1 >>> 25;
			uint num186 = (uint)(p1 << 7);
			p1 = num185 | (int)num186;
			p1 -= -766337246 + _secretKey[35];
			return p1;
		}
		case 135:
		{
			int num183 = p1 >>> 14;
			uint num184 = (uint)(p1 << 18);
			p1 = num183 | (int)num184;
			p1 ^= 0x64590332 ^ p3;
			p1 -= -1997614825 + _secretKey[165];
			return p1;
		}
		case 136:
		{
			int num181 = p1 >>> 28;
			uint num182 = (uint)(p1 << 4);
			p1 = num181 | (int)num182;
			p1 ^= -1305042504 ^ p3;
			p1 = (p1 - _secretKey[57]) * 949096539;
			return p1;
		}
		case 137:
		{
			int num178 = (p1 - p3) ^ _secretKey[192];
			uint num179 = (uint)num178 >> 28;
			uint num180 = (uint)(num178 << 4);
			p1 = (int)(num179 | num180);
			return p1;
		}
		case 138:
			p1 = ((p1 ^ 0x663C3A5F) - p3) ^ _secretKey[135];
			return p1;
		case 139:
			p1 = (p1 - _secretKey[79] - p3) * -307106491;
			return p1;
		case 140:
		{
			p1 ^= 0x300F77A2 ^ p3;
			int num176 = p1 >>> 11;
			uint num177 = (uint)(p1 << 21);
			p1 = num176 | (int)num177;
			p1 -= -408450171 + _secretKey[11];
			return p1;
		}
		case 141:
			p1 = ((p1 - -433941646) ^ p3) - _secretKey[95];
			return p1;
		case 142:
		{
			int num174 = p1 >>> 26;
			uint num175 = (uint)(p1 << 6);
			p1 = num174 | (int)num175;
			p1 ^= 0x7F1AEFC3 ^ p3;
			p1 -= 1775820811 + _secretKey[169];
			return p1;
		}
		case 143:
		{
			int num172 = p1 >>> 2;
			uint num173 = (uint)(p1 << 30);
			p1 = num172 | (int)num173;
			p1 ^= 0x6CF7226 ^ p3;
			p1 = (p1 - _secretKey[19]) * 1566112771;
			return p1;
		}
		case 144:
		{
			p1 ^= -1181275232 ^ p3;
			int num170 = p1 >>> 3;
			uint num171 = (uint)(p1 << 29);
			p1 = num170 | (int)num171;
			p1 -= -650723591 + _secretKey[206];
			return p1;
		}
		case 145:
			p1 = (p1 - _secretKey[169] - p3) * 39803307;
			return p1;
		case 146:
			p1 = ((p1 ^ -1297404981) - p3) ^ _secretKey[154];
			return p1;
		case 147:
		{
			p1 ^= 0x2FC92085 ^ p3;
			int num168 = p1 >>> 18;
			uint num169 = (uint)(p1 << 14);
			p1 = num168 | (int)num169;
			p1 = (p1 - _secretKey[181]) * -1217833329;
			return p1;
		}
		case 148:
		{
			int num166 = p1 >>> 29;
			uint num167 = (uint)(p1 << 3);
			p1 = num166 | (int)num167;
			p1 ^= 0x5D662B05 ^ p3;
			p1 -= -1933121809 + _secretKey[230];
			return p1;
		}
		case 149:
		{
			int num163 = (p1 - p3) ^ _secretKey[188];
			uint num164 = (uint)num163 >> 30;
			uint num165 = (uint)(num163 << 2);
			p1 = (int)(num164 | num165);
			return p1;
		}
		case 150:
		{
			int num160 = (p1 - p3) ^ _secretKey[53];
			uint num161 = (uint)num160 >> 30;
			uint num162 = (uint)(num160 << 2);
			p1 = (int)(num161 | num162);
			return p1;
		}
		case 151:
			p1 = ((p1 - -2119615805) ^ p3) - _secretKey[138];
			return p1;
		case 152:
		{
			p1 ^= 0xD30A7A9 ^ p3;
			int num158 = p1 >>> 16;
			uint num159 = (uint)(p1 << 16);
			p1 = num158 | (int)num159;
			p1 = (p1 - _secretKey[102]) * -1630338257;
			return p1;
		}
		case 153:
		{
			p1 ^= 0x589D6CF8 ^ p3;
			int num156 = p1 >>> 13;
			uint num157 = (uint)(p1 << 19);
			p1 = num156 | (int)num157;
			p1 = (p1 - _secretKey[248]) * -1360595481;
			return p1;
		}
		case 154:
			p1 = (p1 - _secretKey[72] - p3) * 1812161233;
			return p1;
		case 155:
		{
			p1 ^= -81016400 ^ p3;
			int num154 = p1 >>> 17;
			uint num155 = (uint)(p1 << 15);
			p1 = num154 | (int)num155;
			p1 = (p1 - _secretKey[247]) * -47344461;
			return p1;
		}
		case 156:
		{
			p1 ^= -1187848798 ^ p3;
			int num152 = p1 >>> 23;
			uint num153 = (uint)(p1 << 9);
			p1 = num152 | (int)num153;
			p1 = (p1 - _secretKey[252]) * -1858496529;
			return p1;
		}
		case 157:
		{
			int num150 = p1 >>> 16;
			uint num151 = (uint)(p1 << 16);
			p1 = num150 | (int)num151;
			p1 ^= 0x46AFA5AE ^ p3;
			p1 -= 605454035 + _secretKey[108];
			return p1;
		}
		case 158:
		{
			int num148 = p1 >>> 1;
			uint num149 = (uint)(p1 << 31);
			p1 = num148 | (int)num149;
			p1 ^= -451761745 ^ p3;
			p1 -= 2112611413 + _secretKey[235];
			return p1;
		}
		case 159:
			p1 = ((p1 ^ 0x62FC395A) - p3) ^ _secretKey[229];
			return p1;
		case 160:
		{
			p1 ^= -431219573 ^ p3;
			int num146 = p1 >>> 31;
			uint num147 = (uint)(p1 << 1);
			p1 = num146 | (int)num147;
			p1 = (p1 - _secretKey[111]) * 1706905775;
			return p1;
		}
		case 161:
		{
			int num144 = p1 >>> 28;
			uint num145 = (uint)(p1 << 4);
			p1 = num144 | (int)num145;
			p1 = (p1 - _secretKey[198]) * -580820577;
			p1 ^= 0x62E151D5 ^ p3;
			return p1;
		}
		case 162:
		{
			p1 ^= 0x2451BB54 ^ p3;
			int num142 = p1 >>> 20;
			uint num143 = (uint)(p1 << 12);
			p1 = num142 | (int)num143;
			p1 -= -1278798944 + _secretKey[72];
			return p1;
		}
		case 163:
		{
			int num140 = p1 >>> 26;
			uint num141 = (uint)(p1 << 6);
			p1 = num140 | (int)num141;
			p1 ^= -1055021038 ^ p3;
			p1 = (p1 - _secretKey[57]) * -620746171;
			return p1;
		}
		case 164:
		{
			int num138 = p1 >>> 7;
			uint num139 = (uint)(p1 << 25);
			p1 = num138 | (int)num139;
			p1 ^= 0x52CF29A3 ^ p3;
			p1 = (p1 - _secretKey[225]) * 2035776477;
			return p1;
		}
		case 165:
		{
			int num136 = p1 >>> 1;
			uint num137 = (uint)(p1 << 31);
			p1 = num136 | (int)num137;
			p1 -= -1939584600 + _secretKey[124];
			p1 ^= 0x12F4F61D ^ p3;
			return p1;
		}
		case 166:
		{
			int num134 = p1 >>> 14;
			uint num135 = (uint)(p1 << 18);
			p1 = num134 | (int)num135;
			p1 ^= 0x7A0BC1E0 ^ p3;
			p1 = (p1 - _secretKey[184]) * -748679859;
			return p1;
		}
		case 167:
			p1 = ((p1 ^ -312123044) - p3) ^ _secretKey[114];
			return p1;
		case 168:
		{
			int num132 = p1 >>> 1;
			uint num133 = (uint)(p1 << 31);
			p1 = num132 | (int)num133;
			p1 ^= -1299860280 ^ p3;
			p1 -= 1897551751 + _secretKey[139];
			return p1;
		}
		case 169:
		{
			int num129 = (p1 - p3) ^ _secretKey[10];
			uint num130 = (uint)num129 >> 15;
			uint num131 = (uint)(num129 << 17);
			p1 = (int)(num130 | num131);
			return p1;
		}
		case 170:
			p1 = (p1 - _secretKey[60] - p3) * 609589815;
			return p1;
		case 171:
		{
			int num127 = p1 >>> 21;
			uint num128 = (uint)(p1 << 11);
			p1 = num127 | (int)num128;
			p1 = (p1 - _secretKey[242]) * 893240649;
			p1 ^= 0x30EEC0EE ^ p3;
			return p1;
		}
		case 172:
			p1 = ((p1 ^ 0x36E71DAC) - p3) ^ _secretKey[89];
			return p1;
		case 173:
			p1 = ((p1 - -1261901861) ^ p3) - _secretKey[82];
			return p1;
		case 174:
		{
			p1 ^= -1758870671 ^ p3;
			int num125 = p1 >>> 1;
			uint num126 = (uint)(p1 << 31);
			p1 = num125 | (int)num126;
			p1 = (p1 - _secretKey[42]) * -1163763527;
			return p1;
		}
		case 175:
		{
			int num123 = p1 >>> 14;
			uint num124 = (uint)(p1 << 18);
			p1 = num123 | (int)num124;
			p1 -= 1254595032 + _secretKey[10];
			p1 ^= -99371457 ^ p3;
			return p1;
		}
		case 176:
		{
			int num121 = p1;
			uint num122 = (uint)p1;
			p1 = num121 | (int)num122;
			p1 ^= -2036462975 ^ p3;
			p1 -= 1901168605 + _secretKey[131];
			return p1;
		}
		case 177:
		{
			p1 ^= -805817000 ^ p3;
			int num119 = p1 >>> 29;
			uint num120 = (uint)(p1 << 3);
			p1 = num119 | (int)num120;
			p1 = (p1 - _secretKey[29]) * -1809334639;
			return p1;
		}
		case 178:
		{
			int num117 = p1 >>> 12;
			uint num118 = (uint)(p1 << 20);
			p1 = num117 | (int)num118;
			p1 ^= 0x2D7405EB ^ p3;
			p1 -= 28490730 + _secretKey[13];
			return p1;
		}
		case 179:
		{
			int num115 = p1 >>> 24;
			uint num116 = (uint)(p1 << 8);
			p1 = num115 | (int)num116;
			p1 -= -41308497 + _secretKey[85];
			p1 ^= 0x6C013972 ^ p3;
			return p1;
		}
		case 180:
			p1 = ((p1 ^ 0x5D337070) - p3) ^ _secretKey[231];
			return p1;
		case 181:
		{
			p1 ^= -1148350591 ^ p3;
			int num113 = p1 >>> 23;
			uint num114 = (uint)(p1 << 9);
			p1 = num113 | (int)num114;
			p1 -= -542613261 + _secretKey[75];
			return p1;
		}
		case 182:
		{
			int num111 = p1 >>> 19;
			uint num112 = (uint)(p1 << 13);
			p1 = num111 | (int)num112;
			p1 ^= 0x6DD636BF ^ p3;
			p1 -= 1462569147 + _secretKey[135];
			return p1;
		}
		case 183:
		{
			int num109 = p1 >>> 8;
			uint num110 = (uint)(p1 << 24);
			p1 = num109 | (int)num110;
			p1 ^= -159244912 ^ p3;
			p1 = (p1 - _secretKey[15]) * -663204867;
			return p1;
		}
		case 184:
		{
			int num106 = (p1 - p3) ^ _secretKey[230];
			uint num107 = (uint)num106 >> 5;
			uint num108 = (uint)(num106 << 27);
			p1 = (int)(num107 | num108);
			return p1;
		}
		case 185:
		{
			p1 ^= 0x489FBDD0 ^ p3;
			int num104 = p1 >>> 5;
			uint num105 = (uint)(p1 << 27);
			p1 = num104 | (int)num105;
			p1 -= 45305078 + _secretKey[119];
			return p1;
		}
		case 186:
		{
			int num102 = p1;
			uint num103 = (uint)p1;
			p1 = num102 | (int)num103;
			p1 ^= 0x21CD427E ^ p3;
			p1 -= 148564506 + _secretKey[160];
			return p1;
		}
		case 187:
		{
			int num99 = (p1 - p3) ^ _secretKey[242];
			uint num100 = (uint)num99 >> 21;
			uint num101 = (uint)(num99 << 11);
			p1 = (int)(num100 | num101);
			return p1;
		}
		case 188:
		{
			p1 ^= 0x2B878960 ^ p3;
			int num97 = p1;
			uint num98 = (uint)p1;
			p1 = num97 | (int)num98;
			p1 = (p1 - _secretKey[30]) * -1488719571;
			return p1;
		}
		case 189:
		{
			int num94 = (p1 - p3) ^ _secretKey[93];
			uint num95 = (uint)num94 >> 18;
			uint num96 = (uint)(num94 << 14);
			p1 = (int)(num95 | num96);
			return p1;
		}
		case 190:
		{
			int num91 = (p1 - p3) ^ _secretKey[69];
			uint num92 = (uint)num91 >> 29;
			uint num93 = (uint)(num91 << 3);
			p1 = (int)(num92 | num93);
			return p1;
		}
		case 191:
		{
			int num89 = p1 >>> 14;
			uint num90 = (uint)(p1 << 18);
			p1 = num89 | (int)num90;
			p1 = (p1 - _secretKey[153]) * 1590990225;
			p1 ^= 0x57DD0C53 ^ p3;
			return p1;
		}
		case 192:
			p1 = ((p1 - 1345231273) ^ p3) - _secretKey[170];
			return p1;
		case 193:
		{
			int num86 = (p1 - p3) ^ _secretKey[138];
			uint num87 = (uint)num86 >> 28;
			uint num88 = (uint)(num86 << 4);
			p1 = (int)(num87 | num88);
			return p1;
		}
		case 194:
		{
			p1 ^= -1086752221 ^ p3;
			int num84 = p1 >>> 2;
			uint num85 = (uint)(p1 << 30);
			p1 = num84 | (int)num85;
			p1 -= -1649692985 + _secretKey[138];
			return p1;
		}
		case 195:
		{
			int num82 = p1 >>> 5;
			uint num83 = (uint)(p1 << 27);
			p1 = num82 | (int)num83;
			p1 = (p1 - _secretKey[23]) * -718602987;
			p1 ^= 0xCE5661E ^ p3;
			return p1;
		}
		case 196:
		{
			int num80 = p1 >>> 25;
			uint num81 = (uint)(p1 << 7);
			p1 = num80 | (int)num81;
			p1 -= -922639548 + _secretKey[211];
			p1 ^= 0x677B2A8E ^ p3;
			return p1;
		}
		case 197:
		{
			int num78 = p1;
			uint num79 = (uint)p1;
			p1 = num78 | (int)num79;
			p1 -= -1729078426 + _secretKey[124];
			p1 ^= -1590872932 ^ p3;
			return p1;
		}
		case 198:
		{
			int num76 = p1 >>> 13;
			uint num77 = (uint)(p1 << 19);
			p1 = num76 | (int)num77;
			p1 ^= 0x7D3FBC93 ^ p3;
			p1 -= -2086916257 + _secretKey[135];
			return p1;
		}
		case 199:
			p1 = ((p1 ^ -1188487898) - p3) ^ _secretKey[133];
			return p1;
		case 200:
			p1 = (p1 - _secretKey[162] - p3) * -1592735389;
			return p1;
		case 201:
		{
			int num74 = p1 >>> 11;
			uint num75 = (uint)(p1 << 21);
			p1 = num74 | (int)num75;
			p1 -= -1882888353 + _secretKey[153];
			p1 ^= 0x7C6F8472 ^ p3;
			return p1;
		}
		case 202:
		{
			p1 ^= -1855365205 ^ p3;
			int num72 = p1 >>> 22;
			uint num73 = (uint)(p1 << 10);
			p1 = num72 | (int)num73;
			p1 = (p1 - _secretKey[58]) * -1429384213;
			return p1;
		}
		case 203:
			p1 = (p1 - _secretKey[66] - p3) * 180652695;
			return p1;
		case 204:
		{
			int num70 = p1;
			uint num71 = (uint)p1;
			p1 = num70 | (int)num71;
			p1 ^= 0x637AC0C3 ^ p3;
			p1 = (p1 - _secretKey[206]) * 715760713;
			return p1;
		}
		case 205:
			p1 = (p1 - _secretKey[169] - p3) * -19415893;
			return p1;
		case 206:
		{
			int num68 = p1 >>> 14;
			uint num69 = (uint)(p1 << 18);
			p1 = num68 | (int)num69;
			p1 = (p1 - _secretKey[143]) * 408562579;
			p1 ^= -387621173 ^ p3;
			return p1;
		}
		case 207:
			p1 = ((p1 ^ -1302837102) - p3) ^ _secretKey[133];
			return p1;
		case 208:
		{
			int num66 = p1 >>> 29;
			uint num67 = (uint)(p1 << 3);
			p1 = num66 | (int)num67;
			p1 = (p1 - _secretKey[5]) * 199587543;
			p1 ^= 0x47A2F1EF ^ p3;
			return p1;
		}
		case 209:
			p1 = ((p1 - -1698116194) ^ p3) - _secretKey[188];
			return p1;
		case 210:
		{
			int num64 = p1 >>> 3;
			uint num65 = (uint)(p1 << 29);
			p1 = num64 | (int)num65;
			p1 -= -5412811 + _secretKey[40];
			p1 ^= 0x38F8C67E ^ p3;
			return p1;
		}
		case 211:
		{
			int num62 = p1 >>> 16;
			uint num63 = (uint)(p1 << 16);
			p1 = num62 | (int)num63;
			p1 ^= -261186202 ^ p3;
			p1 = (p1 - _secretKey[206]) * 250403797;
			return p1;
		}
		case 212:
			p1 = ((p1 ^ 0x56803EDF) - p3) ^ _secretKey[215];
			return p1;
		case 213:
			p1 = ((p1 - -48271475) ^ p3) - _secretKey[248];
			return p1;
		case 214:
		{
			p1 ^= 0x10BB357B ^ p3;
			int num60 = p1 >>> 31;
			uint num61 = (uint)(p1 << 1);
			p1 = num60 | (int)num61;
			p1 = (p1 - _secretKey[72]) * -1743417391;
			return p1;
		}
		case 215:
		{
			p1 ^= -1507466225 ^ p3;
			int num58 = p1 >>> 17;
			uint num59 = (uint)(p1 << 15);
			p1 = num58 | (int)num59;
			p1 = (p1 - _secretKey[176]) * -795921711;
			return p1;
		}
		case 216:
		{
			int num55 = (p1 - p3) ^ _secretKey[162];
			uint num56 = (uint)num55 >> 23;
			uint num57 = (uint)(num55 << 9);
			p1 = (int)(num56 | num57);
			return p1;
		}
		case 217:
			p1 = ((p1 ^ -1329546797) - p3) ^ _secretKey[108];
			return p1;
		case 218:
		{
			int num53 = p1 >>> 11;
			uint num54 = (uint)(p1 << 21);
			p1 = num53 | (int)num54;
			p1 -= 1710889501 + _secretKey[85];
			p1 ^= 0x32746930 ^ p3;
			return p1;
		}
		case 219:
			p1 = ((p1 ^ -339712479) - p3) ^ _secretKey[127];
			return p1;
		case 220:
		{
			int num51 = p1 >>> 15;
			uint num52 = (uint)(p1 << 17);
			p1 = num51 | (int)num52;
			p1 -= -308188673 + _secretKey[78];
			p1 ^= -1008587035 ^ p3;
			return p1;
		}
		case 221:
			p1 = (p1 - _secretKey[111] - p3) * 773277731;
			return p1;
		case 222:
			p1 = (p1 - _secretKey[198] - p3) * 1149219487;
			return p1;
		case 223:
			p1 = ((p1 - -449129672) ^ p3) - _secretKey[160];
			return p1;
		case 224:
		{
			int num49 = p1 >>> 12;
			uint num50 = (uint)(p1 << 20);
			p1 = num49 | (int)num50;
			p1 ^= -180027834 ^ p3;
			p1 = (p1 - _secretKey[84]) * 102372989;
			return p1;
		}
		case 225:
			p1 = ((p1 ^ 0x38631B12) - p3) ^ _secretKey[58];
			return p1;
		case 226:
		{
			p1 ^= 0x50865707 ^ p3;
			int num47 = p1 >>> 3;
			uint num48 = (uint)(p1 << 29);
			p1 = num47 | (int)num48;
			p1 -= 694016884 + _secretKey[225];
			return p1;
		}
		case 227:
		{
			p1 ^= 0x6426A001 ^ p3;
			int num45 = p1 >>> 28;
			uint num46 = (uint)(p1 << 4);
			p1 = num45 | (int)num46;
			p1 -= -870643939 + _secretKey[168];
			return p1;
		}
		case 228:
		{
			int num42 = (p1 - p3) ^ _secretKey[184];
			uint num43 = (uint)num42 >> 4;
			uint num44 = (uint)(num42 << 28);
			p1 = (int)(num43 | num44);
			return p1;
		}
		case 229:
		{
			p1 ^= -1727043214 ^ p3;
			int num40 = p1 >>> 28;
			uint num41 = (uint)(p1 << 4);
			p1 = num40 | (int)num41;
			p1 -= 1785715822 + _secretKey[199];
			return p1;
		}
		case 230:
			p1 = ((p1 ^ -1277148537) - p3) ^ _secretKey[139];
			return p1;
		case 231:
		{
			int num38 = p1 >>> 10;
			uint num39 = (uint)(p1 << 22);
			p1 = num38 | (int)num39;
			p1 ^= 0x73AF61CF ^ p3;
			p1 = (p1 - _secretKey[226]) * -528829791;
			return p1;
		}
		case 232:
		{
			int num36 = p1 >>> 14;
			uint num37 = (uint)(p1 << 18);
			p1 = num36 | (int)num37;
			p1 = (p1 - _secretKey[171]) * 1486956053;
			p1 ^= -879839609 ^ p3;
			return p1;
		}
		case 233:
			p1 = ((p1 - 328489970) ^ p3) - _secretKey[181];
			return p1;
		case 234:
			p1 = (p1 - _secretKey[89] - p3) * -1387476699;
			return p1;
		case 235:
		{
			int num34 = p1 >>> 8;
			uint num35 = (uint)(p1 << 24);
			p1 = num34 | (int)num35;
			p1 -= -1977097134 + _secretKey[203];
			p1 ^= 0x4CE3D6DB ^ p3;
			return p1;
		}
		case 236:
			p1 = ((p1 - 1890859361) ^ p3) - _secretKey[113];
			return p1;
		case 237:
		{
			p1 ^= 0x557F69CE ^ p3;
			int num32 = p1 >>> 10;
			uint num33 = (uint)(p1 << 22);
			p1 = num32 | (int)num33;
			p1 -= 1045620543 + _secretKey[216];
			return p1;
		}
		case 238:
		{
			int num30 = p1;
			uint num31 = (uint)p1;
			p1 = num30 | (int)num31;
			p1 ^= 0x5EDA0181 ^ p3;
			p1 -= -1706485027 + _secretKey[131];
			return p1;
		}
		case 239:
		{
			int num28 = p1 >>> 24;
			uint num29 = (uint)(p1 << 8);
			p1 = num28 | (int)num29;
			p1 ^= 0x429E4A3D ^ p3;
			p1 -= 1271081841 + _secretKey[29];
			return p1;
		}
		case 240:
		{
			int num26 = p1 >>> 12;
			uint num27 = (uint)(p1 << 20);
			p1 = num26 | (int)num27;
			p1 = (p1 - _secretKey[235]) * 1588287429;
			p1 ^= -842525462 ^ p3;
			return p1;
		}
		case 241:
			p1 = ((p1 - 1030822002) ^ p3) - _secretKey[175];
			return p1;
		case 242:
		{
			p1 ^= 0x3064F2E7 ^ p3;
			int num24 = p1 >>> 16;
			uint num25 = (uint)(p1 << 16);
			p1 = num24 | (int)num25;
			p1 = (p1 - _secretKey[57]) * 769862473;
			return p1;
		}
		case 243:
		{
			p1 ^= -1258702719 ^ p3;
			int num22 = p1 >>> 23;
			uint num23 = (uint)(p1 << 9);
			p1 = num22 | (int)num23;
			p1 -= 656680947 + _secretKey[75];
			return p1;
		}
		case 244:
		{
			int num20 = p1 >>> 19;
			uint num21 = (uint)(p1 << 13);
			p1 = num20 | (int)num21;
			p1 = (p1 - _secretKey[191]) * -883345609;
			p1 ^= 0x569A5BB ^ p3;
			return p1;
		}
		case 245:
		{
			p1 ^= 0x5ED4688 ^ p3;
			int num18 = p1 >>> 16;
			uint num19 = (uint)(p1 << 16);
			p1 = num18 | (int)num19;
			p1 -= -532913580 + _secretKey[15];
			return p1;
		}
		case 246:
		{
			int num16 = p1 >>> 22;
			uint num17 = (uint)(p1 << 10);
			p1 = num16 | (int)num17;
			p1 ^= 0x57B6D078 ^ p3;
			p1 = (p1 - _secretKey[230]) * -599880499;
			return p1;
		}
		case 247:
		{
			int num14 = p1 >>> 26;
			uint num15 = (uint)(p1 << 6);
			p1 = num14 | (int)num15;
			p1 = (p1 - _secretKey[15]) * -1447936463;
			p1 ^= 0x73B5FAC5 ^ p3;
			return p1;
		}
		case 248:
		{
			p1 ^= 0x79E59D55 ^ p3;
			int num12 = p1 >>> 18;
			uint num13 = (uint)(p1 << 14);
			p1 = num12 | (int)num13;
			p1 -= 883137918 + _secretKey[96];
			return p1;
		}
		case 249:
		{
			int num9 = (p1 - p3) ^ _secretKey[165];
			uint num10 = (uint)num9 >> 13;
			uint num11 = (uint)(num9 << 19);
			p1 = (int)(num10 | num11);
			return p1;
		}
		case 250:
			p1 = ((p1 - -394947456) ^ p3) - _secretKey[96];
			return p1;
		case 251:
		{
			int num6 = (p1 - p3) ^ _secretKey[93];
			uint num7 = (uint)num6 >> 18;
			uint num8 = (uint)(num6 << 14);
			p1 = (int)(num7 | num8);
			return p1;
		}
		case 252:
			p1 = ((p1 - 1917332797) ^ p3) - _secretKey[69];
			return p1;
		case 253:
		{
			int num4 = p1 >>> 14;
			uint num5 = (uint)(p1 << 18);
			p1 = num4 | (int)num5;
			p1 ^= -1509317223 ^ p3;
			p1 -= 1006809939 + _secretKey[113];
			return p1;
		}
		case 254:
		{
			int num = (p1 - p3) ^ _secretKey[170];
			uint num2 = (uint)num >> 9;
			uint num3 = (uint)(num << 23);
			p1 = (int)(num2 | num3);
			return p1;
		}
		case 255:
			p1 = ((p1 - 683715132) ^ p3) - _secretKey[138];
			return p1;
		default:
			throw new Exception($"Invalid opCode:{p2}");
		}
	}
}
