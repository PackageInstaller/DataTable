using System;
using _0024B;

namespace Obfuz.EncryptionVM;

public class GeneratedEncryptionVirtualMachine : _0024j
{
	private const int kOpCodeBits = 8;

	private const int kOpCodeCount = 256;

	private const int kOpCodeMask = 255;

	private readonly int[] _secretKey;

	public override int OpCodeCount => 256;

	public GeneratedEncryptionVirtualMachine(byte[] _1)
	{
		_secretKey = _0024j._0024etc(_1);
	}

	public override int Encrypt(int _1, int _1, int _1)
	{
		uint num = (uint)_1;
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
			uint num4 = num2 & 0xFF;
			_1 = ExecuteEncrypt(_1, (int)num4, _1);
			num2 >>= 8;
		}
		return _1;
	}

	public override int Decrypt(int _1, int _1, int _1)
	{
		for (uint num = (uint)_1; num != 0; num >>= 8)
		{
			uint num2 = num & 0xFF;
			_1 = ExecuteDecrypt(_1, (int)num2, _1);
		}
		return _1;
	}

	private int ExecuteEncrypt(int _1, int _1, int _1)
	{
		switch (_1)
		{
		case 0:
			_1 = _1 * 598188269 + _secretKey[84] + _1;
			return _1;
		case 1:
		{
			_1 = _1 * 1350058129 + _secretKey[136];
			int num365 = _1 << 4;
			uint num366 = (uint)_1 >> 28;
			_1 = num365 | (int)num366;
			_1 ^= 0x6C536C05 ^ _1;
			return _1;
		}
		case 2:
		{
			_1 = _1 * -1144218503 + _secretKey[246];
			_1 ^= -1498541961 ^ _1;
			int num363 = _1 << 5;
			uint num364 = (uint)_1 >> 27;
			_1 = num363 | (int)num364;
			return _1;
		}
		case 3:
		{
			_1 += -1207833585 + _secretKey[26];
			int num361 = _1;
			uint num362 = (uint)_1;
			_1 = num361 | (int)num362;
			_1 ^= 0x1C0C97E ^ _1;
			return _1;
		}
		case 4:
		{
			int num359 = _1 << 18;
			uint num360 = (uint)_1 >> 14;
			_1 = (int)(((uint)num359 | num360) ^ (uint)_secretKey[85]) + _1;
			return _1;
		}
		case 5:
		{
			_1 = _1 * -1447238259 + _secretKey[165];
			_1 ^= 0x5228B1E ^ _1;
			int num357 = _1;
			uint num358 = (uint)_1;
			_1 = num357 | (int)num358;
			return _1;
		}
		case 6:
		{
			_1 += -1856354856 + _secretKey[178];
			int num355 = _1 << 29;
			uint num356 = (uint)_1 >> 3;
			_1 = num355 | (int)num356;
			_1 ^= -1262500500 ^ _1;
			return _1;
		}
		case 7:
			_1 = ((_1 ^ _secretKey[53]) + _1) ^ 0x27AA2F45;
			return _1;
		case 8:
		{
			_1 ^= -1044567439 ^ _1;
			_1 = _1 * -1860181607 + _secretKey[206];
			int num353 = _1 << 16;
			uint num354 = (uint)_1 >> 16;
			_1 = num353 | (int)num354;
			return _1;
		}
		case 9:
			_1 = _1 * 522878123 + _secretKey[196] + _1;
			return _1;
		case 10:
		{
			_1 ^= -755609206 ^ _1;
			_1 += -1035239660 + _secretKey[199];
			int num351 = _1 << 10;
			uint num352 = (uint)_1 >> 22;
			_1 = num351 | (int)num352;
			return _1;
		}
		case 11:
			_1 = ((_1 + _secretKey[89]) ^ _1) + -1177184477;
			return _1;
		case 12:
		{
			int num349 = _1 << 29;
			uint num350 = (uint)_1 >> 3;
			_1 = (int)(((uint)num349 | num350) ^ (uint)_secretKey[23]) + _1;
			return _1;
		}
		case 13:
		{
			_1 ^= -1510419150 ^ _1;
			_1 = _1 * -93709937 + _secretKey[68];
			int num347 = _1 << 19;
			uint num348 = (uint)_1 >> 13;
			_1 = num347 | (int)num348;
			return _1;
		}
		case 14:
		{
			_1 = _1 * 2015893433 + _secretKey[156];
			int num345 = _1 << 6;
			uint num346 = (uint)_1 >> 26;
			_1 = num345 | (int)num346;
			_1 ^= -1134639492 ^ _1;
			return _1;
		}
		case 15:
		{
			int num343 = _1 << 7;
			uint num344 = (uint)_1 >> 25;
			_1 = (int)(((uint)num343 | num344) ^ (uint)_secretKey[95]) + _1;
			return _1;
		}
		case 16:
		{
			_1 ^= -759315565 ^ _1;
			_1 = _1 * -436699251 + _secretKey[79];
			int num341 = _1 << 6;
			uint num342 = (uint)_1 >> 26;
			_1 = num341 | (int)num342;
			return _1;
		}
		case 17:
		{
			_1 = _1 * 1266530571 + _secretKey[75];
			int num339 = _1 << 2;
			uint num340 = (uint)_1 >> 30;
			_1 = num339 | (int)num340;
			_1 ^= -3885258 ^ _1;
			return _1;
		}
		case 18:
		{
			_1 = _1 * -259404705 + _secretKey[153];
			_1 ^= 0x47FABA0B ^ _1;
			int num337 = _1 << 9;
			uint num338 = (uint)_1 >> 23;
			_1 = num337 | (int)num338;
			return _1;
		}
		case 19:
		{
			_1 = _1 * 1042624059 + _secretKey[86];
			int num335 = _1 << 11;
			uint num336 = (uint)_1 >> 21;
			_1 = num335 | (int)num336;
			_1 ^= 0x2F40B213 ^ _1;
			return _1;
		}
		case 20:
			_1 = ((_1 + _secretKey[194]) ^ _1) + -512520382;
			return _1;
		case 21:
			_1 = ((_1 ^ _secretKey[195]) + _1) ^ -1864951858;
			return _1;
		case 22:
		{
			int num333 = _1 << 15;
			uint num334 = (uint)_1 >> 17;
			_1 = (int)(((uint)num333 | num334) ^ (uint)_secretKey[2]) + _1;
			return _1;
		}
		case 23:
			_1 = _1 * -463118297 + _secretKey[203] + _1;
			return _1;
		case 24:
			_1 = ((_1 + _secretKey[110]) ^ _1) + 2026667919;
			return _1;
		case 25:
		{
			_1 += 848657810 + _secretKey[133];
			_1 ^= 0x176842D5 ^ _1;
			int num331 = _1 << 15;
			uint num332 = (uint)_1 >> 17;
			_1 = num331 | (int)num332;
			return _1;
		}
		case 26:
		{
			int num329 = _1 << 5;
			uint num330 = (uint)_1 >> 27;
			_1 = (int)(((uint)num329 | num330) ^ (uint)_secretKey[93]) + _1;
			return _1;
		}
		case 27:
		{
			_1 ^= 0x4D2AFA9E ^ _1;
			_1 += 1284012732 + _secretKey[58];
			int num327 = _1 << 30;
			uint num328 = (uint)_1 >> 2;
			_1 = num327 | (int)num328;
			return _1;
		}
		case 28:
		{
			_1 ^= -1438081752 ^ _1;
			_1 = _1 * -1171400509 + _secretKey[138];
			int num325 = _1 << 29;
			uint num326 = (uint)_1 >> 3;
			_1 = num325 | (int)num326;
			return _1;
		}
		case 29:
		{
			int num323 = _1 << 6;
			uint num324 = (uint)_1 >> 26;
			_1 = (int)(((uint)num323 | num324) ^ (uint)_secretKey[240]) + _1;
			return _1;
		}
		case 30:
		{
			_1 = _1 * 1892661727 + _secretKey[215];
			int num321 = _1 << 24;
			uint num322 = (uint)_1 >> 8;
			_1 = num321 | (int)num322;
			_1 ^= 0x5F0B948D ^ _1;
			return _1;
		}
		case 31:
		{
			int num319 = _1 << 19;
			uint num320 = (uint)_1 >> 13;
			_1 = (int)(((uint)num319 | num320) ^ (uint)_secretKey[49]) + _1;
			return _1;
		}
		case 32:
		{
			_1 ^= 0xD7B6F1F ^ _1;
			_1 += -1038657413 + _secretKey[247];
			int num317 = _1 << 17;
			uint num318 = (uint)_1 >> 15;
			_1 = num317 | (int)num318;
			return _1;
		}
		case 33:
		{
			_1 ^= -484591087 ^ _1;
			_1 += 459902223 + _secretKey[252];
			int num315 = _1 << 23;
			uint num316 = (uint)_1 >> 9;
			_1 = num315 | (int)num316;
			return _1;
		}
		case 34:
		{
			_1 = _1 * -1382643267 + _secretKey[211];
			_1 ^= 0x46B64B6C ^ _1;
			int num313 = _1 << 14;
			uint num314 = (uint)_1 >> 18;
			_1 = num313 | (int)num314;
			return _1;
		}
		case 35:
		{
			_1 ^= 0x62D53F1D ^ _1;
			_1 += -283413931 + _secretKey[235];
			int num311 = _1 << 15;
			uint num312 = (uint)_1 >> 17;
			_1 = num311 | (int)num312;
			return _1;
		}
		case 36:
			_1 = ((_1 ^ _secretKey[90]) + _1) ^ -1892941953;
			return _1;
		case 37:
		{
			_1 ^= -1297440001 ^ _1;
			_1 = _1 * -1166749617 + _secretKey[111];
			int num309 = _1 << 31;
			uint num310 = (uint)_1 >> 1;
			_1 = num309 | (int)num310;
			return _1;
		}
		case 38:
		{
			_1 = _1 * -375439505 + _secretKey[213];
			int num307 = _1 << 31;
			uint num308 = (uint)_1 >> 1;
			_1 = num307 | (int)num308;
			_1 ^= 0x50A78FC6 ^ _1;
			return _1;
		}
		case 39:
		{
			_1 ^= -934836680 ^ _1;
			_1 += 873171360 + _secretKey[72];
			int num305 = _1 << 20;
			uint num306 = (uint)_1 >> 12;
			_1 = num305 | (int)num306;
			return _1;
		}
		case 40:
		{
			_1 = _1 * 1427441479 + _secretKey[140];
			_1 ^= -28088263 ^ _1;
			int num303 = _1 << 18;
			uint num304 = (uint)_1 >> 14;
			_1 = num303 | (int)num304;
			return _1;
		}
		case 41:
		{
			_1 += 969234286 + _secretKey[116];
			int num301 = _1 << 1;
			uint num302 = (uint)_1 >> 31;
			_1 = num301 | (int)num302;
			_1 ^= -312111197 ^ _1;
			return _1;
		}
		case 42:
			_1 = _1 * -1130955295 + _secretKey[29] + _1;
			return _1;
		case 43:
		{
			int num299 = _1 << 28;
			uint num300 = (uint)_1 >> 4;
			_1 = (int)(((uint)num299 | num300) ^ (uint)_secretKey[1]) + _1;
			return _1;
		}
		case 44:
		{
			int num297 = _1 << 4;
			uint num298 = (uint)_1 >> 28;
			_1 = (int)(((uint)num297 | num298) ^ (uint)_secretKey[184]) + _1;
			return _1;
		}
		case 45:
		{
			_1 = _1 * -1782633617 + _secretKey[199];
			_1 ^= 0x3FA9575C ^ _1;
			int num295 = _1 << 18;
			uint num296 = (uint)_1 >> 14;
			_1 = num295 | (int)num296;
			return _1;
		}
		case 46:
		{
			_1 ^= 0xBB27987 ^ _1;
			_1 = _1 * -1852817781 + _secretKey[200];
			int num293 = _1 << 1;
			uint num294 = (uint)_1 >> 31;
			_1 = num293 | (int)num294;
			return _1;
		}
		case 47:
		{
			_1 = _1 * -50587953 + _secretKey[10];
			_1 ^= -1964107221 ^ _1;
			int num291 = _1 << 7;
			uint num292 = (uint)_1 >> 25;
			_1 = num291 | (int)num292;
			return _1;
		}
		case 48:
		{
			_1 = _1 * 1216851115 + _secretKey[238];
			_1 ^= -38668552 ^ _1;
			int num289 = _1 << 18;
			uint num290 = (uint)_1 >> 14;
			_1 = num289 | (int)num290;
			return _1;
		}
		case 49:
			_1 = _1 * -2133817615 + _secretKey[172] + _1;
			return _1;
		case 50:
		{
			_1 += 1412414820 + _secretKey[219];
			_1 ^= -2098495662 ^ _1;
			int num287 = _1 << 11;
			uint num288 = (uint)_1 >> 21;
			_1 = num287 | (int)num288;
			return _1;
		}
		case 51:
		{
			int num285 = _1 << 10;
			uint num286 = (uint)_1 >> 22;
			_1 = (int)(((uint)num285 | num286) ^ (uint)_secretKey[97]) + _1;
			return _1;
		}
		case 52:
		{
			_1 = _1 * -1791837593 + _secretKey[63];
			int num283 = _1 << 24;
			uint num284 = (uint)_1 >> 8;
			_1 = num283 | (int)num284;
			_1 ^= -21948406 ^ _1;
			return _1;
		}
		case 53:
		{
			int num281 = _1 << 7;
			uint num282 = (uint)_1 >> 25;
			_1 = (int)(((uint)num281 | num282) ^ (uint)_secretKey[221]) + _1;
			return _1;
		}
		case 54:
			_1 = _1 * -1220403071 + _secretKey[96] + _1;
			return _1;
		case 55:
		{
			_1 = _1 * -867896207 + _secretKey[29];
			int num279 = _1 << 29;
			uint num280 = (uint)_1 >> 3;
			_1 = num279 | (int)num280;
			_1 ^= -1022882984 ^ _1;
			return _1;
		}
		case 56:
		{
			_1 ^= 0x7E7C55EA ^ _1;
			_1 = _1 * 957274637 + _secretKey[235];
			int num277 = _1 << 12;
			uint num278 = (uint)_1 >> 20;
			_1 = num277 | (int)num278;
			return _1;
		}
		case 57:
		{
			_1 += -503448718 + _secretKey[175];
			int num275 = _1 << 21;
			uint num276 = (uint)_1 >> 11;
			_1 = num275 | (int)num276;
			_1 ^= -720824840 ^ _1;
			return _1;
		}
		case 58:
			_1 = _1 * -280528271 + _secretKey[231] + _1;
			return _1;
		case 59:
		{
			int num273 = _1 << 19;
			uint num274 = (uint)_1 >> 13;
			_1 = (int)(((uint)num273 | num274) ^ (uint)_secretKey[75]) + _1;
			return _1;
		}
		case 60:
		{
			_1 = _1 * -1403438719 + _secretKey[171];
			int num271 = _1 << 27;
			uint num272 = (uint)_1 >> 5;
			_1 = num271 | (int)num272;
			_1 ^= 0x54AED587 ^ _1;
			return _1;
		}
		case 61:
		{
			_1 ^= 0x516F5E53 ^ _1;
			_1 = _1 * -1583570963 + _secretKey[84];
			int num269 = _1 << 15;
			uint num270 = (uint)_1 >> 17;
			_1 = num269 | (int)num270;
			return _1;
		}
		case 62:
		{
			_1 = _1 * 24444809 + _secretKey[132];
			_1 ^= -1974823163 ^ _1;
			int num267 = _1 << 6;
			uint num268 = (uint)_1 >> 26;
			_1 = num267 | (int)num268;
			return _1;
		}
		case 63:
		{
			int num265 = _1 << 22;
			uint num266 = (uint)_1 >> 10;
			_1 = (int)(((uint)num265 | num266) ^ (uint)_secretKey[119]) + _1;
			return _1;
		}
		case 64:
			_1 = ((_1 ^ _secretKey[15]) + _1) ^ 0x4B3DE3D0;
			return _1;
		case 65:
			_1 = ((_1 + _secretKey[126]) ^ _1) + 1780280992;
			return _1;
		case 66:
		{
			_1 = _1 * -1871888237 + _secretKey[85];
			_1 ^= -1198162446 ^ _1;
			int num263 = _1 << 13;
			uint num264 = (uint)_1 >> 19;
			_1 = num263 | (int)num264;
			return _1;
		}
		case 67:
			_1 = _1 * 931252767 + _secretKey[128] + _1;
			return _1;
		case 68:
		{
			int num261 = _1 << 24;
			uint num262 = (uint)_1 >> 8;
			_1 = (int)(((uint)num261 | num262) ^ (uint)_secretKey[178]) + _1;
			return _1;
		}
		case 69:
			_1 = ((_1 ^ _secretKey[61]) + _1) ^ 0x6250426C;
			return _1;
		case 70:
		{
			_1 = _1 * -100486091 + _secretKey[83];
			int num259 = _1 << 17;
			uint num260 = (uint)_1 >> 15;
			_1 = num259 | (int)num260;
			_1 ^= 0x329D5699 ^ _1;
			return _1;
		}
		case 71:
		{
			int num257 = _1 << 16;
			uint num258 = (uint)_1 >> 16;
			_1 = (int)(((uint)num257 | num258) ^ (uint)_secretKey[169]) + _1;
			return _1;
		}
		case 72:
		{
			_1 ^= 0x3FACC4C4 ^ _1;
			_1 += -2092062916 + _secretKey[138];
			int num255 = _1 << 20;
			uint num256 = (uint)_1 >> 12;
			_1 = num255 | (int)num256;
			return _1;
		}
		case 73:
			_1 = _1 * -729679733 + _secretKey[34] + _1;
			return _1;
		case 74:
		{
			_1 = _1 * -1624925351 + _secretKey[30];
			int num253 = _1 << 29;
			uint num254 = (uint)_1 >> 3;
			_1 = num253 | (int)num254;
			_1 ^= -145743337 ^ _1;
			return _1;
		}
		case 75:
		{
			_1 = _1 * -1768166349 + _secretKey[142];
			int num251 = _1 << 4;
			uint num252 = (uint)_1 >> 28;
			_1 = num251 | (int)num252;
			_1 ^= 0x10BED2D3 ^ _1;
			return _1;
		}
		case 76:
			_1 = _1 * -1708700487 + _secretKey[156] + _1;
			return _1;
		case 77:
		{
			_1 += 314625916 + _secretKey[192];
			int num249 = _1 << 7;
			uint num250 = (uint)_1 >> 25;
			_1 = num249 | (int)num250;
			_1 ^= 0x3150155F ^ _1;
			return _1;
		}
		case 78:
			_1 = _1 * 875189907 + _secretKey[141] + _1;
			return _1;
		case 79:
		{
			_1 += 1607953190 + _secretKey[133];
			_1 ^= -11549173 ^ _1;
			int num247 = _1 << 11;
			uint num248 = (uint)_1 >> 21;
			_1 = num247 | (int)num248;
			return _1;
		}
		case 80:
		{
			_1 ^= -1454482890 ^ _1;
			_1 += 687186546 + _secretKey[95];
			int num245 = _1 << 25;
			uint num246 = (uint)_1 >> 7;
			_1 = num245 | (int)num246;
			return _1;
		}
		case 81:
			_1 = ((_1 ^ _secretKey[195]) + _1) ^ 0x3091C9A9;
			return _1;
		case 82:
		{
			_1 += 1998643542 + _secretKey[171];
			int num243 = _1 << 19;
			uint num244 = (uint)_1 >> 13;
			_1 = num243 | (int)num244;
			_1 ^= 0xCB6DB26 ^ _1;
			return _1;
		}
		case 83:
		{
			_1 += 542686146 + _secretKey[249];
			int num241 = _1 << 14;
			uint num242 = (uint)_1 >> 18;
			_1 = num241 | (int)num242;
			_1 ^= -696314173 ^ _1;
			return _1;
		}
		case 84:
		{
			_1 += 1734820207 + _secretKey[2];
			int num239 = _1 << 9;
			uint num240 = (uint)_1 >> 23;
			_1 = num239 | (int)num240;
			_1 ^= 0x7137F27 ^ _1;
			return _1;
		}
		case 85:
			_1 = ((_1 ^ _secretKey[143]) + _1) ^ 0x5C9BBC9A;
			return _1;
		case 86:
		{
			_1 += -217984331 + _secretKey[146];
			int num237 = _1 << 5;
			uint num238 = (uint)_1 >> 27;
			_1 = num237 | (int)num238;
			_1 ^= -1402843691 ^ _1;
			return _1;
		}
		case 87:
			_1 = _1 * 1078374119 + _secretKey[5] + _1;
			return _1;
		case 88:
		{
			_1 = _1 * -975647447 + _secretKey[158];
			int num235 = _1 << 28;
			uint num236 = (uint)_1 >> 4;
			_1 = num235 | (int)num236;
			_1 ^= -2044505542 ^ _1;
			return _1;
		}
		case 89:
			_1 = ((_1 + _secretKey[40]) ^ _1) + -1213654475;
			return _1;
		case 90:
		{
			_1 ^= -1886972278 ^ _1;
			_1 = _1 * 275510141 + _secretKey[206];
			int num233 = _1 << 6;
			uint num234 = (uint)_1 >> 26;
			_1 = num233 | (int)num234;
			return _1;
		}
		case 91:
		{
			_1 += -1724625239 + _secretKey[223];
			int num231 = _1 << 23;
			uint num232 = (uint)_1 >> 9;
			_1 = num231 | (int)num232;
			_1 ^= -979249928 ^ _1;
			return _1;
		}
		case 92:
			_1 = ((_1 ^ _secretKey[83]) + _1) ^ -1104541704;
			return _1;
		case 93:
			_1 = ((_1 ^ _secretKey[31]) + _1) ^ 0x128BC648;
			return _1;
		case 94:
		{
			_1 ^= 0x6F198F7 ^ _1;
			_1 = _1 * 13120561 + _secretKey[176];
			int num229 = _1 << 17;
			uint num230 = (uint)_1 >> 15;
			_1 = num229 | (int)num230;
			return _1;
		}
		case 95:
		{
			_1 = _1 * -1932552195 + _secretKey[87];
			int num227 = _1 << 2;
			uint num228 = (uint)_1 >> 30;
			_1 = num227 | (int)num228;
			_1 ^= 0x7F29AEBD ^ _1;
			return _1;
		}
		case 96:
		{
			_1 = _1 * 126641773 + _secretKey[174];
			int num225 = _1 << 16;
			uint num226 = (uint)_1 >> 16;
			_1 = num225 | (int)num226;
			_1 ^= 0xD71641D ^ _1;
			return _1;
		}
		case 97:
		{
			_1 = _1 * -1013570837 + _secretKey[175];
			int num223 = _1 << 1;
			uint num224 = (uint)_1 >> 31;
			_1 = num223 | (int)num224;
			_1 ^= -1703839105 ^ _1;
			return _1;
		}
		case 98:
		{
			_1 ^= -447564571 ^ _1;
			_1 += -1783079937 + _secretKey[78];
			int num221 = _1 << 15;
			uint num222 = (uint)_1 >> 17;
			_1 = num221 | (int)num222;
			return _1;
		}
		case 99:
			_1 = ((_1 ^ _secretKey[111]) + _1) ^ -316631669;
			return _1;
		case 100:
		{
			_1 ^= -405694625 ^ _1;
			_1 = _1 * 1711408839 + _secretKey[252];
			int num219 = _1 << 24;
			uint num220 = (uint)_1 >> 8;
			_1 = num219 | (int)num220;
			return _1;
		}
		case 101:
		{
			_1 = _1 * -910384311 + _secretKey[212];
			_1 ^= -1551058348 ^ _1;
			int num217 = _1 << 6;
			uint num218 = (uint)_1 >> 26;
			_1 = num217 | (int)num218;
			return _1;
		}
		case 102:
			_1 = ((_1 + _secretKey[18]) ^ _1) + -853736135;
			return _1;
		case 103:
			_1 = ((_1 + _secretKey[116]) ^ _1) + 1321376878;
			return _1;
		case 104:
		{
			_1 = _1 * 1039555235 + _secretKey[7];
			int num215 = _1;
			uint num216 = (uint)_1;
			_1 = num215 | (int)num216;
			_1 ^= 0x2049A51D ^ _1;
			return _1;
		}
		case 105:
		{
			_1 += -822594180 + _secretKey[1];
			int num213 = _1 << 4;
			uint num214 = (uint)_1 >> 28;
			_1 = num213 | (int)num214;
			_1 ^= 0x4621A084 ^ _1;
			return _1;
		}
		case 106:
			_1 = ((_1 + _secretKey[110]) ^ _1) + -882893600;
			return _1;
		case 107:
		{
			_1 = _1 * -346726819 + _secretKey[114];
			int num211 = _1 << 23;
			uint num212 = (uint)_1 >> 9;
			_1 = num211 | (int)num212;
			_1 ^= -1566546809 ^ _1;
			return _1;
		}
		case 108:
			_1 = _1 * -981516343 + _secretKey[97] + _1;
			return _1;
		case 109:
		{
			_1 ^= -72794161 ^ _1;
			_1 += 1161425930 + _secretKey[43];
			int num209 = _1 << 7;
			uint num210 = (uint)_1 >> 25;
			_1 = num209 | (int)num210;
			return _1;
		}
		case 110:
			_1 = ((_1 + _secretKey[238]) ^ _1) + -1619543125;
			return _1;
		case 111:
		{
			_1 ^= 0x45C3C9F2 ^ _1;
			_1 += -1766468683 + _secretKey[241];
			int num207 = _1 << 12;
			uint num208 = (uint)_1 >> 20;
			_1 = num207 | (int)num208;
			return _1;
		}
		case 112:
		{
			_1 += 251687012 + _secretKey[219];
			_1 ^= 0x1340E252 ^ _1;
			int num205 = _1 << 11;
			uint num206 = (uint)_1 >> 21;
			_1 = num205 | (int)num206;
			return _1;
		}
		case 113:
			_1 = ((_1 + _secretKey[97]) ^ _1) + -1049972438;
			return _1;
		case 114:
		{
			_1 ^= -492239002 ^ _1;
			_1 = _1 * -1496840897 + _secretKey[216];
			int num203 = _1 << 10;
			uint num204 = (uint)_1 >> 22;
			_1 = num203 | (int)num204;
			return _1;
		}
		case 115:
			_1 = ((_1 + _secretKey[221]) ^ _1) + -748126329;
			return _1;
		case 116:
		{
			_1 += -441051263 + _secretKey[96];
			_1 ^= -5933889 ^ _1;
			int num201 = _1 << 17;
			uint num202 = (uint)_1 >> 15;
			_1 = num201 | (int)num202;
			return _1;
		}
		case 117:
		{
			_1 = _1 * -1850062787 + _secretKey[88];
			int num199 = _1 << 11;
			uint num200 = (uint)_1 >> 21;
			_1 = num199 | (int)num200;
			_1 ^= 0x206B2EEA ^ _1;
			return _1;
		}
		case 118:
			_1 = _1 * -747527445 + _secretKey[140] + _1;
			return _1;
		case 119:
		{
			int num197 = _1 << 18;
			uint num198 = (uint)_1 >> 14;
			_1 = (int)(((uint)num197 | num198) ^ (uint)_secretKey[175]) + _1;
			return _1;
		}
		case 120:
		{
			_1 = _1 * 345252089 + _secretKey[57];
			int num195 = _1 << 16;
			uint num196 = (uint)_1 >> 16;
			_1 = num195 | (int)num196;
			_1 ^= 0x4D84BCE7 ^ _1;
			return _1;
		}
		case 121:
		{
			_1 ^= -547380749 ^ _1;
			_1 += 678597707 + _secretKey[119];
			int num193 = _1 << 1;
			uint num194 = (uint)_1 >> 31;
			_1 = num193 | (int)num194;
			return _1;
		}
		case 122:
		{
			_1 ^= 0x28BEEFBB ^ _1;
			_1 = _1 * -145367929 + _secretKey[191];
			int num191 = _1 << 19;
			uint num192 = (uint)_1 >> 13;
			_1 = num191 | (int)num192;
			return _1;
		}
		case 123:
		{
			int num189 = _1 << 20;
			uint num190 = (uint)_1 >> 12;
			_1 = (int)(((uint)num189 | num190) ^ (uint)_secretKey[15]) + _1;
			return _1;
		}
		case 124:
		{
			int num187 = _1 << 8;
			uint num188 = (uint)_1 >> 24;
			_1 = (int)(((uint)num187 | num188) ^ (uint)_secretKey[132]) + _1;
			return _1;
		}
		case 125:
			_1 = _1 * 1436085223 + _secretKey[120] + _1;
			return _1;
		case 126:
			_1 = ((_1 + _secretKey[197]) ^ _1) + -1374139785;
			return _1;
		case 127:
		{
			int num185 = _1 << 15;
			uint num186 = (uint)_1 >> 17;
			_1 = (int)(((uint)num185 | num186) ^ (uint)_secretKey[26]) + _1;
			return _1;
		}
		case 128:
		{
			_1 ^= 0x545B777E ^ _1;
			_1 += 723646816 + _secretKey[146];
			int num183 = _1 << 21;
			uint num184 = (uint)_1 >> 11;
			_1 = num183 | (int)num184;
			return _1;
		}
		case 129:
		{
			_1 += 1410706317 + _secretKey[165];
			int num181 = _1 << 30;
			uint num182 = (uint)_1 >> 2;
			_1 = num181 | (int)num182;
			_1 ^= 0x7F187A80 ^ _1;
			return _1;
		}
		case 130:
		{
			_1 ^= 0x4B65EFD8 ^ _1;
			_1 += -483221582 + _secretKey[93];
			int num179 = _1 << 12;
			uint num180 = (uint)_1 >> 20;
			_1 = num179 | (int)num180;
			return _1;
		}
		case 131:
		{
			_1 += -1872731835 + _secretKey[53];
			_1 ^= 0x5B4D8553 ^ _1;
			int num177 = _1 << 17;
			uint num178 = (uint)_1 >> 15;
			_1 = num177 | (int)num178;
			return _1;
		}
		case 132:
		{
			_1 += 264114638 + _secretKey[240];
			_1 ^= 0x12475CA9 ^ _1;
			int num175 = _1 << 10;
			uint num176 = (uint)_1 >> 22;
			_1 = num175 | (int)num176;
			return _1;
		}
		case 133:
		{
			_1 += 824712252 + _secretKey[138];
			int num173 = _1 << 20;
			uint num174 = (uint)_1 >> 12;
			_1 = num173 | (int)num174;
			_1 ^= -1266414649 ^ _1;
			return _1;
		}
		case 134:
		{
			_1 += -766337246 + _secretKey[35];
			int num171 = _1 << 25;
			uint num172 = (uint)_1 >> 7;
			_1 = num171 | (int)num172;
			_1 ^= 0x7F2E3F1E ^ _1;
			return _1;
		}
		case 135:
		{
			_1 += -1997614825 + _secretKey[165];
			_1 ^= 0x64590332 ^ _1;
			int num169 = _1 << 14;
			uint num170 = (uint)_1 >> 18;
			_1 = num169 | (int)num170;
			return _1;
		}
		case 136:
		{
			_1 = _1 * 278699987 + _secretKey[57];
			_1 ^= -1305042504 ^ _1;
			int num167 = _1 << 28;
			uint num168 = (uint)_1 >> 4;
			_1 = num167 | (int)num168;
			return _1;
		}
		case 137:
		{
			int num165 = _1 << 28;
			uint num166 = (uint)_1 >> 4;
			_1 = (int)(((uint)num165 | num166) ^ (uint)_secretKey[192]) + _1;
			return _1;
		}
		case 138:
			_1 = ((_1 ^ _secretKey[135]) + _1) ^ 0x663C3A5F;
			return _1;
		case 139:
			_1 = _1 * 1809423757 + _secretKey[79] + _1;
			return _1;
		case 140:
		{
			_1 += -408450171 + _secretKey[11];
			int num163 = _1 << 11;
			uint num164 = (uint)_1 >> 21;
			_1 = num163 | (int)num164;
			_1 ^= 0x300F77A2 ^ _1;
			return _1;
		}
		case 141:
			_1 = ((_1 + _secretKey[95]) ^ _1) + -433941646;
			return _1;
		case 142:
		{
			_1 += 1775820811 + _secretKey[169];
			_1 ^= 0x7F1AEFC3 ^ _1;
			int num161 = _1 << 26;
			uint num162 = (uint)_1 >> 6;
			_1 = num161 | (int)num162;
			return _1;
		}
		case 143:
		{
			_1 = _1 * 457346731 + _secretKey[19];
			_1 ^= 0x6CF7226 ^ _1;
			int num159 = _1 << 2;
			uint num160 = (uint)_1 >> 30;
			_1 = num159 | (int)num160;
			return _1;
		}
		case 144:
		{
			_1 += -650723591 + _secretKey[206];
			int num157 = _1 << 3;
			uint num158 = (uint)_1 >> 29;
			_1 = num157 | (int)num158;
			_1 ^= -1181275232 ^ _1;
			return _1;
		}
		case 145:
			_1 = _1 * 1369495811 + _secretKey[169] + _1;
			return _1;
		case 146:
			_1 = ((_1 ^ _secretKey[154]) + _1) ^ -1297404981;
			return _1;
		case 147:
		{
			_1 = _1 * 787548271 + _secretKey[181];
			int num155 = _1 << 18;
			uint num156 = (uint)_1 >> 14;
			_1 = num155 | (int)num156;
			_1 ^= 0x2FC92085 ^ _1;
			return _1;
		}
		case 148:
		{
			_1 += -1933121809 + _secretKey[230];
			_1 ^= 0x5D662B05 ^ _1;
			int num153 = _1 << 29;
			uint num154 = (uint)_1 >> 3;
			_1 = num153 | (int)num154;
			return _1;
		}
		case 149:
		{
			int num151 = _1 << 30;
			uint num152 = (uint)_1 >> 2;
			_1 = (int)(((uint)num151 | num152) ^ (uint)_secretKey[188]) + _1;
			return _1;
		}
		case 150:
		{
			int num149 = _1 << 30;
			uint num150 = (uint)_1 >> 2;
			_1 = (int)(((uint)num149 | num150) ^ (uint)_secretKey[53]) + _1;
			return _1;
		}
		case 151:
			_1 = ((_1 + _secretKey[138]) ^ _1) + -2119615805;
			return _1;
		case 152:
		{
			_1 = _1 * 1289692111 + _secretKey[102];
			int num147 = _1 << 16;
			uint num148 = (uint)_1 >> 16;
			_1 = num147 | (int)num148;
			_1 ^= 0xD30A7A9 ^ _1;
			return _1;
		}
		case 153:
		{
			_1 = _1 * -414757417 + _secretKey[248];
			int num145 = _1 << 13;
			uint num146 = (uint)_1 >> 19;
			_1 = num145 | (int)num146;
			_1 ^= 0x589D6CF8 ^ _1;
			return _1;
		}
		case 154:
			_1 = _1 * 1625437745 + _secretKey[72] + _1;
			return _1;
		case 155:
		{
			_1 = _1 * 1500723835 + _secretKey[247];
			int num143 = _1 << 17;
			uint num144 = (uint)_1 >> 15;
			_1 = num143 | (int)num144;
			_1 ^= -81016400 ^ _1;
			return _1;
		}
		case 156:
		{
			_1 = _1 * -939493617 + _secretKey[252];
			int num141 = _1 << 23;
			uint num142 = (uint)_1 >> 9;
			_1 = num141 | (int)num142;
			_1 ^= -1187848798 ^ _1;
			return _1;
		}
		case 157:
		{
			_1 += 605454035 + _secretKey[108];
			_1 ^= 0x46AFA5AE ^ _1;
			int num139 = _1 << 16;
			uint num140 = (uint)_1 >> 16;
			_1 = num139 | (int)num140;
			return _1;
		}
		case 158:
		{
			_1 += 2112611413 + _secretKey[235];
			_1 ^= -451761745 ^ _1;
			int num137 = _1 << 1;
			uint num138 = (uint)_1 >> 31;
			_1 = num137 | (int)num138;
			return _1;
		}
		case 159:
			_1 = ((_1 ^ _secretKey[229]) + _1) ^ 0x62FC395A;
			return _1;
		case 160:
		{
			_1 = _1 * 1280312911 + _secretKey[111];
			int num135 = _1 << 31;
			uint num136 = (uint)_1 >> 1;
			_1 = num135 | (int)num136;
			_1 ^= -431219573 ^ _1;
			return _1;
		}
		case 161:
		{
			_1 ^= 0x62E151D5 ^ _1;
			_1 = _1 * 642349663 + _secretKey[198];
			int num133 = _1 << 28;
			uint num134 = (uint)_1 >> 4;
			_1 = num133 | (int)num134;
			return _1;
		}
		case 162:
		{
			_1 += -1278798944 + _secretKey[72];
			int num131 = _1 << 20;
			uint num132 = (uint)_1 >> 12;
			_1 = num131 | (int)num132;
			_1 ^= 0x2451BB54 ^ _1;
			return _1;
		}
		case 163:
		{
			_1 = _1 * -1217570675 + _secretKey[57];
			_1 ^= -1055021038 ^ _1;
			int num129 = _1 << 26;
			uint num130 = (uint)_1 >> 6;
			_1 = num129 | (int)num130;
			return _1;
		}
		case 164:
		{
			_1 = _1 * 1129428085 + _secretKey[225];
			_1 ^= 0x52CF29A3 ^ _1;
			int num127 = _1 << 7;
			uint num128 = (uint)_1 >> 25;
			_1 = num127 | (int)num128;
			return _1;
		}
		case 165:
		{
			_1 ^= 0x12F4F61D ^ _1;
			_1 += -1939584600 + _secretKey[124];
			int num125 = _1 << 1;
			uint num126 = (uint)_1 >> 31;
			_1 = num125 | (int)num126;
			return _1;
		}
		case 166:
		{
			_1 = _1 * 601748357 + _secretKey[184];
			_1 ^= 0x7A0BC1E0 ^ _1;
			int num123 = _1 << 14;
			uint num124 = (uint)_1 >> 18;
			_1 = num123 | (int)num124;
			return _1;
		}
		case 167:
			_1 = ((_1 ^ _secretKey[114]) + _1) ^ -312123044;
			return _1;
		case 168:
		{
			_1 += 1897551751 + _secretKey[139];
			_1 ^= -1299860280 ^ _1;
			int num121 = _1 << 1;
			uint num122 = (uint)_1 >> 31;
			_1 = num121 | (int)num122;
			return _1;
		}
		case 169:
		{
			int num119 = _1 << 15;
			uint num120 = (uint)_1 >> 17;
			_1 = (int)(((uint)num119 | num120) ^ (uint)_secretKey[10]) + _1;
			return _1;
		}
		case 170:
			_1 = _1 * -1716044921 + _secretKey[60] + _1;
			return _1;
		case 171:
		{
			_1 ^= 0x30EEC0EE ^ _1;
			_1 = _1 * 1295924473 + _secretKey[242];
			int num117 = _1 << 21;
			uint num118 = (uint)_1 >> 11;
			_1 = num117 | (int)num118;
			return _1;
		}
		case 172:
			_1 = ((_1 ^ _secretKey[89]) + _1) ^ 0x36E71DAC;
			return _1;
		case 173:
			_1 = ((_1 + _secretKey[82]) ^ _1) + -1261901861;
			return _1;
		case 174:
		{
			_1 = _1 * 1029416329 + _secretKey[42];
			int num115 = _1 << 1;
			uint num116 = (uint)_1 >> 31;
			_1 = num115 | (int)num116;
			_1 ^= -1758870671 ^ _1;
			return _1;
		}
		case 175:
		{
			_1 ^= -99371457 ^ _1;
			_1 += 1254595032 + _secretKey[10];
			int num113 = _1 << 14;
			uint num114 = (uint)_1 >> 18;
			_1 = num113 | (int)num114;
			return _1;
		}
		case 176:
		{
			_1 += 1901168605 + _secretKey[131];
			_1 ^= -2036462975 ^ _1;
			int num111 = _1;
			uint num112 = (uint)_1;
			_1 = num111 | (int)num112;
			return _1;
		}
		case 177:
		{
			_1 = _1 * 383500913 + _secretKey[29];
			int num109 = _1 << 29;
			uint num110 = (uint)_1 >> 3;
			_1 = num109 | (int)num110;
			_1 ^= -805817000 ^ _1;
			return _1;
		}
		case 178:
		{
			_1 += 28490730 + _secretKey[13];
			_1 ^= 0x2D7405EB ^ _1;
			int num107 = _1 << 12;
			uint num108 = (uint)_1 >> 20;
			_1 = num107 | (int)num108;
			return _1;
		}
		case 179:
		{
			_1 ^= 0x6C013972 ^ _1;
			_1 += -41308497 + _secretKey[85];
			int num105 = _1 << 24;
			uint num106 = (uint)_1 >> 8;
			_1 = num105 | (int)num106;
			return _1;
		}
		case 180:
			_1 = ((_1 ^ _secretKey[231]) + _1) ^ 0x5D337070;
			return _1;
		case 181:
		{
			_1 += -542613261 + _secretKey[75];
			int num103 = _1 << 23;
			uint num104 = (uint)_1 >> 9;
			_1 = num103 | (int)num104;
			_1 ^= -1148350591 ^ _1;
			return _1;
		}
		case 182:
		{
			_1 += 1462569147 + _secretKey[135];
			_1 ^= 0x6DD636BF ^ _1;
			int num101 = _1 << 19;
			uint num102 = (uint)_1 >> 13;
			_1 = num101 | (int)num102;
			return _1;
		}
		case 183:
		{
			_1 = _1 * 934570325 + _secretKey[15];
			_1 ^= -159244912 ^ _1;
			int num99 = _1 << 8;
			uint num100 = (uint)_1 >> 24;
			_1 = num99 | (int)num100;
			return _1;
		}
		case 184:
		{
			int num97 = _1 << 5;
			uint num98 = (uint)_1 >> 27;
			_1 = (int)(((uint)num97 | num98) ^ (uint)_secretKey[230]) + _1;
			return _1;
		}
		case 185:
		{
			_1 += 45305078 + _secretKey[119];
			int num95 = _1 << 5;
			uint num96 = (uint)_1 >> 27;
			_1 = num95 | (int)num96;
			_1 ^= 0x489FBDD0 ^ _1;
			return _1;
		}
		case 186:
		{
			_1 += 148564506 + _secretKey[160];
			_1 ^= 0x21CD427E ^ _1;
			int num93 = _1;
			uint num94 = (uint)_1;
			_1 = num93 | (int)num94;
			return _1;
		}
		case 187:
		{
			int num91 = _1 << 21;
			uint num92 = (uint)_1 >> 11;
			_1 = (int)(((uint)num91 | num92) ^ (uint)_secretKey[242]) + _1;
			return _1;
		}
		case 188:
		{
			_1 = _1 * -1881635163 + _secretKey[30];
			int num89 = _1;
			uint num90 = (uint)_1;
			_1 = num89 | (int)num90;
			_1 ^= 0x2B878960 ^ _1;
			return _1;
		}
		case 189:
		{
			int num87 = _1 << 18;
			uint num88 = (uint)_1 >> 14;
			_1 = (int)(((uint)num87 | num88) ^ (uint)_secretKey[93]) + _1;
			return _1;
		}
		case 190:
		{
			int num85 = _1 << 29;
			uint num86 = (uint)_1 >> 3;
			_1 = (int)(((uint)num85 | num86) ^ (uint)_secretKey[69]) + _1;
			return _1;
		}
		case 191:
		{
			_1 ^= 0x57DD0C53 ^ _1;
			_1 = _1 * 1888537457 + _secretKey[153];
			int num83 = _1 << 14;
			uint num84 = (uint)_1 >> 18;
			_1 = num83 | (int)num84;
			return _1;
		}
		case 192:
			_1 = ((_1 + _secretKey[170]) ^ _1) + 1345231273;
			return _1;
		case 193:
		{
			int num81 = _1 << 28;
			uint num82 = (uint)_1 >> 4;
			_1 = (int)(((uint)num81 | num82) ^ (uint)_secretKey[138]) + _1;
			return _1;
		}
		case 194:
		{
			_1 += -1649692985 + _secretKey[138];
			int num79 = _1 << 2;
			uint num80 = (uint)_1 >> 30;
			_1 = num79 | (int)num80;
			_1 ^= -1086752221 ^ _1;
			return _1;
		}
		case 195:
		{
			_1 ^= 0xCE5661E ^ _1;
			_1 = _1 * 198928957 + _secretKey[23];
			int num77 = _1 << 5;
			uint num78 = (uint)_1 >> 27;
			_1 = num77 | (int)num78;
			return _1;
		}
		case 196:
		{
			_1 ^= 0x677B2A8E ^ _1;
			_1 += -922639548 + _secretKey[211];
			int num75 = _1 << 25;
			uint num76 = (uint)_1 >> 7;
			_1 = num75 | (int)num76;
			return _1;
		}
		case 197:
		{
			_1 ^= -1590872932 ^ _1;
			_1 += -1729078426 + _secretKey[124];
			int num73 = _1;
			uint num74 = (uint)_1;
			_1 = num73 | (int)num74;
			return _1;
		}
		case 198:
		{
			_1 += -2086916257 + _secretKey[135];
			_1 ^= 0x7D3FBC93 ^ _1;
			int num71 = _1 << 13;
			uint num72 = (uint)_1 >> 19;
			_1 = num71 | (int)num72;
			return _1;
		}
		case 199:
			_1 = ((_1 ^ _secretKey[133]) + _1) ^ -1188487898;
			return _1;
		case 200:
			_1 = _1 * -165216181 + _secretKey[162] + _1;
			return _1;
		case 201:
		{
			_1 ^= 0x7C6F8472 ^ _1;
			_1 += -1882888353 + _secretKey[153];
			int num69 = _1 << 11;
			uint num70 = (uint)_1 >> 21;
			_1 = num69 | (int)num70;
			return _1;
		}
		case 202:
		{
			_1 = _1 * -1941291837 + _secretKey[58];
			int num67 = _1 << 22;
			uint num68 = (uint)_1 >> 10;
			_1 = num67 | (int)num68;
			_1 ^= -1855365205 ^ _1;
			return _1;
		}
		case 203:
			_1 = _1 * 2036569383 + _secretKey[66] + _1;
			return _1;
		case 204:
		{
			_1 = _1 * 795577849 + _secretKey[206];
			_1 ^= 0x637AC0C3 ^ _1;
			int num65 = _1;
			uint num66 = (uint)_1;
			_1 = num65 | (int)num66;
			return _1;
		}
		case 205:
			_1 = _1 * -1063887357 + _secretKey[169] + _1;
			return _1;
		case 206:
		{
			_1 ^= -387621173 ^ _1;
			_1 = _1 * 413706907 + _secretKey[143];
			int num63 = _1 << 14;
			uint num64 = (uint)_1 >> 18;
			_1 = num63 | (int)num64;
			return _1;
		}
		case 207:
			_1 = ((_1 ^ _secretKey[133]) + _1) ^ -1302837102;
			return _1;
		case 208:
		{
			_1 ^= 0x47A2F1EF ^ _1;
			_1 = _1 * -1349002009 + _secretKey[5];
			int num61 = _1 << 29;
			uint num62 = (uint)_1 >> 3;
			_1 = num61 | (int)num62;
			return _1;
		}
		case 209:
			_1 = ((_1 + _secretKey[188]) ^ _1) + -1698116194;
			return _1;
		case 210:
		{
			_1 ^= 0x38F8C67E ^ _1;
			_1 += -5412811 + _secretKey[40];
			int num59 = _1 << 3;
			uint num60 = (uint)_1 >> 29;
			_1 = num59 | (int)num60;
			return _1;
		}
		case 211:
		{
			_1 = _1 * 1209501053 + _secretKey[206];
			_1 ^= -261186202 ^ _1;
			int num57 = _1 << 16;
			uint num58 = (uint)_1 >> 16;
			_1 = num57 | (int)num58;
			return _1;
		}
		case 212:
			_1 = ((_1 ^ _secretKey[215]) + _1) ^ 0x56803EDF;
			return _1;
		case 213:
			_1 = ((_1 + _secretKey[248]) ^ _1) + -48271475;
			return _1;
		case 214:
		{
			_1 = _1 * -685299407 + _secretKey[72];
			int num55 = _1 << 31;
			uint num56 = (uint)_1 >> 1;
			_1 = num55 | (int)num56;
			_1 ^= 0x10BB357B ^ _1;
			return _1;
		}
		case 215:
		{
			_1 = _1 * 1188587057 + _secretKey[176];
			int num53 = _1 << 17;
			uint num54 = (uint)_1 >> 15;
			_1 = num53 | (int)num54;
			_1 ^= -1507466225 ^ _1;
			return _1;
		}
		case 216:
		{
			int num51 = _1 << 23;
			uint num52 = (uint)_1 >> 9;
			_1 = (int)(((uint)num51 | num52) ^ (uint)_secretKey[162]) + _1;
			return _1;
		}
		case 217:
			_1 = ((_1 ^ _secretKey[108]) + _1) ^ -1329546797;
			return _1;
		case 218:
		{
			_1 ^= 0x32746930 ^ _1;
			_1 += 1710889501 + _secretKey[85];
			int num49 = _1 << 11;
			uint num50 = (uint)_1 >> 21;
			_1 = num49 | (int)num50;
			return _1;
		}
		case 219:
			_1 = ((_1 ^ _secretKey[127]) + _1) ^ -339712479;
			return _1;
		case 220:
		{
			_1 ^= -1008587035 ^ _1;
			_1 += -308188673 + _secretKey[78];
			int num47 = _1 << 15;
			uint num48 = (uint)_1 >> 17;
			_1 = num47 | (int)num48;
			return _1;
		}
		case 221:
			_1 = _1 * -2016434293 + _secretKey[111] + _1;
			return _1;
		case 222:
			_1 = _1 * -491329185 + _secretKey[198] + _1;
			return _1;
		case 223:
			_1 = ((_1 + _secretKey[160]) ^ _1) + -449129672;
			return _1;
		case 224:
		{
			_1 = _1 * -86469931 + _secretKey[84];
			_1 ^= -180027834 ^ _1;
			int num45 = _1 << 12;
			uint num46 = (uint)_1 >> 20;
			_1 = num45 | (int)num46;
			return _1;
		}
		case 225:
			_1 = ((_1 ^ _secretKey[58]) + _1) ^ 0x38631B12;
			return _1;
		case 226:
		{
			_1 += 694016884 + _secretKey[225];
			int num43 = _1 << 3;
			uint num44 = (uint)_1 >> 29;
			_1 = num43 | (int)num44;
			_1 ^= 0x50865707 ^ _1;
			return _1;
		}
		case 227:
		{
			_1 += -870643939 + _secretKey[168];
			int num41 = _1 << 28;
			uint num42 = (uint)_1 >> 4;
			_1 = num41 | (int)num42;
			_1 ^= 0x6426A001 ^ _1;
			return _1;
		}
		case 228:
		{
			int num39 = _1 << 4;
			uint num40 = (uint)_1 >> 28;
			_1 = (int)(((uint)num39 | num40) ^ (uint)_secretKey[184]) + _1;
			return _1;
		}
		case 229:
		{
			_1 += 1785715822 + _secretKey[199];
			int num37 = _1 << 28;
			uint num38 = (uint)_1 >> 4;
			_1 = num37 | (int)num38;
			_1 ^= -1727043214 ^ _1;
			return _1;
		}
		case 230:
			_1 = ((_1 ^ _secretKey[139]) + _1) ^ -1277148537;
			return _1;
		case 231:
		{
			_1 = _1 * 1298248033 + _secretKey[226];
			_1 ^= 0x73AF61CF ^ _1;
			int num35 = _1 << 10;
			uint num36 = (uint)_1 >> 22;
			_1 = num35 | (int)num36;
			return _1;
		}
		case 232:
		{
			_1 ^= -879839609 ^ _1;
			_1 = _1 * 1286764861 + _secretKey[171];
			int num33 = _1 << 14;
			uint num34 = (uint)_1 >> 18;
			_1 = num33 | (int)num34;
			return _1;
		}
		case 233:
			_1 = ((_1 + _secretKey[181]) ^ _1) + 328489970;
			return _1;
		case 234:
			_1 = _1 * -1393808723 + _secretKey[89] + _1;
			return _1;
		case 235:
		{
			_1 ^= 0x4CE3D6DB ^ _1;
			_1 += -1977097134 + _secretKey[203];
			int num31 = _1 << 8;
			uint num32 = (uint)_1 >> 24;
			_1 = num31 | (int)num32;
			return _1;
		}
		case 236:
			_1 = ((_1 + _secretKey[113]) ^ _1) + 1890859361;
			return _1;
		case 237:
		{
			_1 += 1045620543 + _secretKey[216];
			int num29 = _1 << 10;
			uint num30 = (uint)_1 >> 22;
			_1 = num29 | (int)num30;
			_1 ^= 0x557F69CE ^ _1;
			return _1;
		}
		case 238:
		{
			_1 += -1706485027 + _secretKey[131];
			_1 ^= 0x5EDA0181 ^ _1;
			int num27 = _1;
			uint num28 = (uint)_1;
			_1 = num27 | (int)num28;
			return _1;
		}
		case 239:
		{
			_1 += 1271081841 + _secretKey[29];
			_1 ^= 0x429E4A3D ^ _1;
			int num25 = _1 << 24;
			uint num26 = (uint)_1 >> 8;
			_1 = num25 | (int)num26;
			return _1;
		}
		case 240:
		{
			_1 ^= -842525462 ^ _1;
			_1 = _1 * 1426591501 + _secretKey[235];
			int num23 = _1 << 12;
			uint num24 = (uint)_1 >> 20;
			_1 = num23 | (int)num24;
			return _1;
		}
		case 241:
			_1 = ((_1 + _secretKey[175]) ^ _1) + 1030822002;
			return _1;
		case 242:
		{
			_1 = _1 * 1176352505 + _secretKey[57];
			int num21 = _1 << 16;
			uint num22 = (uint)_1 >> 16;
			_1 = num21 | (int)num22;
			_1 ^= 0x3064F2E7 ^ _1;
			return _1;
		}
		case 243:
		{
			_1 += 656680947 + _secretKey[75];
			int num19 = _1 << 23;
			uint num20 = (uint)_1 >> 9;
			_1 = num19 | (int)num20;
			_1 ^= -1258702719 ^ _1;
			return _1;
		}
		case 244:
		{
			_1 ^= 0x569A5BB ^ _1;
			_1 = _1 * -1741148537 + _secretKey[191];
			int num17 = _1 << 19;
			uint num18 = (uint)_1 >> 13;
			_1 = num17 | (int)num18;
			return _1;
		}
		case 245:
		{
			_1 += -532913580 + _secretKey[15];
			int num15 = _1 << 16;
			uint num16 = (uint)_1 >> 16;
			_1 = num15 | (int)num16;
			_1 ^= 0x5ED4688 ^ _1;
			return _1;
		}
		case 246:
		{
			_1 = _1 * 1306804229 + _secretKey[230];
			_1 ^= 0x57B6D078 ^ _1;
			int num13 = _1 << 22;
			uint num14 = (uint)_1 >> 10;
			_1 = num13 | (int)num14;
			return _1;
		}
		case 247:
		{
			_1 ^= 0x73B5FAC5 ^ _1;
			_1 = _1 * -939631919 + _secretKey[15];
			int num11 = _1 << 26;
			uint num12 = (uint)_1 >> 6;
			_1 = num11 | (int)num12;
			return _1;
		}
		case 248:
		{
			_1 += 883137918 + _secretKey[96];
			int num9 = _1 << 18;
			uint num10 = (uint)_1 >> 14;
			_1 = num9 | (int)num10;
			_1 ^= 0x79E59D55 ^ _1;
			return _1;
		}
		case 249:
		{
			int num7 = _1 << 13;
			uint num8 = (uint)_1 >> 19;
			_1 = (int)(((uint)num7 | num8) ^ (uint)_secretKey[165]) + _1;
			return _1;
		}
		case 250:
			_1 = ((_1 + _secretKey[96]) ^ _1) + -394947456;
			return _1;
		case 251:
		{
			int num5 = _1 << 18;
			uint num6 = (uint)_1 >> 14;
			_1 = (int)(((uint)num5 | num6) ^ (uint)_secretKey[93]) + _1;
			return _1;
		}
		case 252:
			_1 = ((_1 + _secretKey[69]) ^ _1) + 1917332797;
			return _1;
		case 253:
		{
			_1 += 1006809939 + _secretKey[113];
			_1 ^= -1509317223 ^ _1;
			int num3 = _1 << 14;
			uint num4 = (uint)_1 >> 18;
			_1 = num3 | (int)num4;
			return _1;
		}
		case 254:
		{
			int num = _1 << 9;
			uint num2 = (uint)_1 >> 23;
			_1 = (int)(((uint)num | num2) ^ (uint)_secretKey[170]) + _1;
			return _1;
		}
		case 255:
			_1 = ((_1 + _secretKey[138]) ^ _1) + 683715132;
			return _1;
		default:
			throw new Exception($"Invalid opCode:{_1}");
		}
	}

	private int ExecuteDecrypt(int _1, int _1, int _1)
	{
		switch (_1)
		{
		case 0:
			_1 = (_1 - _secretKey[84] - _1) * -1954824987;
			return _1;
		case 1:
		{
			_1 ^= 0x6C536C05 ^ _1;
			int num398 = _1 >>> 4;
			uint num399 = (uint)(_1 << 28);
			_1 = num398 | (int)num399;
			_1 = (_1 - _secretKey[136]) * -2114748303;
			return _1;
		}
		case 2:
		{
			int num396 = _1 >>> 5;
			uint num397 = (uint)(_1 << 27);
			_1 = num396 | (int)num397;
			_1 ^= -1498541961 ^ _1;
			_1 = (_1 - _secretKey[246]) * -203485751;
			return _1;
		}
		case 3:
		{
			_1 ^= 0x1C0C97E ^ _1;
			int num394 = _1;
			uint num395 = (uint)_1;
			_1 = num394 | (int)num395;
			_1 -= -1207833585 + _secretKey[26];
			return _1;
		}
		case 4:
		{
			int num391 = (_1 - _1) ^ _secretKey[85];
			uint num392 = (uint)num391 >> 18;
			uint num393 = (uint)(num391 << 14);
			_1 = (int)(num392 | num393);
			return _1;
		}
		case 5:
		{
			int num389 = _1;
			uint num390 = (uint)_1;
			_1 = num389 | (int)num390;
			_1 ^= 0x5228B1E ^ _1;
			_1 = (_1 - _secretKey[165]) * -327424699;
			return _1;
		}
		case 6:
		{
			_1 ^= -1262500500 ^ _1;
			int num387 = _1 >>> 29;
			uint num388 = (uint)(_1 << 3);
			_1 = num387 | (int)num388;
			_1 -= -1856354856 + _secretKey[178];
			return _1;
		}
		case 7:
			_1 = ((_1 ^ 0x27AA2F45) - _1) ^ _secretKey[53];
			return _1;
		case 8:
		{
			int num385 = _1 >>> 16;
			uint num386 = (uint)(_1 << 16);
			_1 = num385 | (int)num386;
			_1 = (_1 - _secretKey[206]) * -1476140375;
			_1 ^= -1044567439 ^ _1;
			return _1;
		}
		case 9:
			_1 = (_1 - _secretKey[196] - _1) * 2125307395;
			return _1;
		case 10:
		{
			int num383 = _1 >>> 10;
			uint num384 = (uint)(_1 << 22);
			_1 = num383 | (int)num384;
			_1 -= -1035239660 + _secretKey[199];
			_1 ^= -755609206 ^ _1;
			return _1;
		}
		case 11:
			_1 = ((_1 - -1177184477) ^ _1) - _secretKey[89];
			return _1;
		case 12:
		{
			int num380 = (_1 - _1) ^ _secretKey[23];
			uint num381 = (uint)num380 >> 29;
			uint num382 = (uint)(num380 << 3);
			_1 = (int)(num381 | num382);
			return _1;
		}
		case 13:
		{
			int num378 = _1 >>> 19;
			uint num379 = (uint)(_1 << 13);
			_1 = num378 | (int)num379;
			_1 = (_1 - _secretKey[68]) * 1170138479;
			_1 ^= -1510419150 ^ _1;
			return _1;
		}
		case 14:
		{
			_1 ^= -1134639492 ^ _1;
			int num376 = _1 >>> 6;
			uint num377 = (uint)(_1 << 26);
			_1 = num376 | (int)num377;
			_1 = (_1 - _secretKey[156]) * 275824265;
			return _1;
		}
		case 15:
		{
			int num373 = (_1 - _1) ^ _secretKey[95];
			uint num374 = (uint)num373 >> 7;
			uint num375 = (uint)(num373 << 25);
			_1 = (int)(num374 | num375);
			return _1;
		}
		case 16:
		{
			int num371 = _1 >>> 6;
			uint num372 = (uint)(_1 << 26);
			_1 = num371 | (int)num372;
			_1 = (_1 - _secretKey[79]) * 1552472901;
			_1 ^= -759315565 ^ _1;
			return _1;
		}
		case 17:
		{
			_1 ^= -3885258 ^ _1;
			int num369 = _1 >>> 2;
			uint num370 = (uint)(_1 << 30);
			_1 = num369 | (int)num370;
			_1 = (_1 - _secretKey[75]) * -1943909725;
			return _1;
		}
		case 18:
		{
			int num367 = _1 >>> 9;
			uint num368 = (uint)(_1 << 23);
			_1 = num367 | (int)num368;
			_1 ^= 0x47FABA0B ^ _1;
			_1 = (_1 - _secretKey[153]) * 1985974175;
			return _1;
		}
		case 19:
		{
			_1 ^= 0x2F40B213 ^ _1;
			int num365 = _1 >>> 11;
			uint num366 = (uint)(_1 << 21);
			_1 = num365 | (int)num366;
			_1 = (_1 - _secretKey[86]) * 1412922099;
			return _1;
		}
		case 20:
			_1 = ((_1 - -512520382) ^ _1) - _secretKey[194];
			return _1;
		case 21:
			_1 = ((_1 ^ -1864951858) - _1) ^ _secretKey[195];
			return _1;
		case 22:
		{
			int num362 = (_1 - _1) ^ _secretKey[2];
			uint num363 = (uint)num362 >> 15;
			uint num364 = (uint)(num362 << 17);
			_1 = (int)(num363 | num364);
			return _1;
		}
		case 23:
			_1 = (_1 - _secretKey[203] - _1) * 891162519;
			return _1;
		case 24:
			_1 = ((_1 - 2026667919) ^ _1) - _secretKey[110];
			return _1;
		case 25:
		{
			int num360 = _1 >>> 15;
			uint num361 = (uint)(_1 << 17);
			_1 = num360 | (int)num361;
			_1 ^= 0x176842D5 ^ _1;
			_1 -= 848657810 + _secretKey[133];
			return _1;
		}
		case 26:
		{
			int num357 = (_1 - _1) ^ _secretKey[93];
			uint num358 = (uint)num357 >> 5;
			uint num359 = (uint)(num357 << 27);
			_1 = (int)(num358 | num359);
			return _1;
		}
		case 27:
		{
			int num355 = _1 >>> 30;
			uint num356 = (uint)(_1 << 2);
			_1 = num355 | (int)num356;
			_1 -= 1284012732 + _secretKey[58];
			_1 ^= 0x4D2AFA9E ^ _1;
			return _1;
		}
		case 28:
		{
			int num353 = _1 >>> 29;
			uint num354 = (uint)(_1 << 3);
			_1 = num353 | (int)num354;
			_1 = (_1 - _secretKey[138]) * -708470805;
			_1 ^= -1438081752 ^ _1;
			return _1;
		}
		case 29:
		{
			int num350 = (_1 - _1) ^ _secretKey[240];
			uint num351 = (uint)num350 >> 6;
			uint num352 = (uint)(num350 << 26);
			_1 = (int)(num351 | num352);
			return _1;
		}
		case 30:
		{
			_1 ^= 0x5F0B948D ^ _1;
			int num348 = _1 >>> 24;
			uint num349 = (uint)(_1 << 8);
			_1 = num348 | (int)num349;
			_1 = (_1 - _secretKey[215]) * 1857241631;
			return _1;
		}
		case 31:
		{
			int num345 = (_1 - _1) ^ _secretKey[49];
			uint num346 = (uint)num345 >> 19;
			uint num347 = (uint)(num345 << 13);
			_1 = (int)(num346 | num347);
			return _1;
		}
		case 32:
		{
			int num343 = _1 >>> 17;
			uint num344 = (uint)(_1 << 15);
			_1 = num343 | (int)num344;
			_1 -= -1038657413 + _secretKey[247];
			_1 ^= 0xD7B6F1F ^ _1;
			return _1;
		}
		case 33:
		{
			int num341 = _1 >>> 23;
			uint num342 = (uint)(_1 << 9);
			_1 = num341 | (int)num342;
			_1 -= 459902223 + _secretKey[252];
			_1 ^= -484591087 ^ _1;
			return _1;
		}
		case 34:
		{
			int num339 = _1 >>> 14;
			uint num340 = (uint)(_1 << 18);
			_1 = num339 | (int)num340;
			_1 ^= 0x46B64B6C ^ _1;
			_1 = (_1 - _secretKey[211]) * 1159592341;
			return _1;
		}
		case 35:
		{
			int num337 = _1 >>> 15;
			uint num338 = (uint)(_1 << 17);
			_1 = num337 | (int)num338;
			_1 -= -283413931 + _secretKey[235];
			_1 ^= 0x62D53F1D ^ _1;
			return _1;
		}
		case 36:
			_1 = ((_1 ^ -1892941953) - _1) ^ _secretKey[90];
			return _1;
		case 37:
		{
			int num335 = _1 >>> 31;
			uint num336 = (uint)(_1 << 1);
			_1 = num335 | (int)num336;
			_1 = (_1 - _secretKey[111]) * -674216273;
			_1 ^= -1297440001 ^ _1;
			return _1;
		}
		case 38:
		{
			_1 ^= 0x50A78FC6 ^ _1;
			int num333 = _1 >>> 31;
			uint num334 = (uint)(_1 << 1);
			_1 = num333 | (int)num334;
			_1 = (_1 - _secretKey[213]) * 803536783;
			return _1;
		}
		case 39:
		{
			int num331 = _1 >>> 20;
			uint num332 = (uint)(_1 << 12);
			_1 = num331 | (int)num332;
			_1 -= 873171360 + _secretKey[72];
			_1 ^= -934836680 ^ _1;
			return _1;
		}
		case 40:
		{
			int num329 = _1 >>> 18;
			uint num330 = (uint)(_1 << 14);
			_1 = num329 | (int)num330;
			_1 ^= -28088263 ^ _1;
			_1 = (_1 - _secretKey[140]) * 1881436791;
			return _1;
		}
		case 41:
		{
			_1 ^= -312111197 ^ _1;
			int num327 = _1 >>> 1;
			uint num328 = (uint)(_1 << 31);
			_1 = num327 | (int)num328;
			_1 -= 969234286 + _secretKey[116];
			return _1;
		}
		case 42:
			_1 = (_1 - _secretKey[29] - _1) * 2102789665;
			return _1;
		case 43:
		{
			int num324 = (_1 - _1) ^ _secretKey[1];
			uint num325 = (uint)num324 >> 28;
			uint num326 = (uint)(num324 << 4);
			_1 = (int)(num325 | num326);
			return _1;
		}
		case 44:
		{
			int num321 = (_1 - _1) ^ _secretKey[184];
			uint num322 = (uint)num321 >> 4;
			uint num323 = (uint)(num321 << 28);
			_1 = (int)(num322 | num323);
			return _1;
		}
		case 45:
		{
			int num319 = _1 >>> 18;
			uint num320 = (uint)(_1 << 14);
			_1 = num319 | (int)num320;
			_1 ^= 0x3FA9575C ^ _1;
			_1 = (_1 - _secretKey[199]) * 85627791;
			return _1;
		}
		case 46:
		{
			int num317 = _1 >>> 1;
			uint num318 = (uint)(_1 << 31);
			_1 = num317 | (int)num318;
			_1 = (_1 - _secretKey[200]) * 1138735395;
			_1 ^= 0xBB27987 ^ _1;
			return _1;
		}
		case 47:
		{
			int num315 = _1 >>> 7;
			uint num316 = (uint)(_1 << 25);
			_1 = num315 | (int)num316;
			_1 ^= -1964107221 ^ _1;
			_1 = (_1 - _secretKey[10]) * -1413533649;
			return _1;
		}
		case 48:
		{
			int num313 = _1 >>> 18;
			uint num314 = (uint)(_1 << 14);
			_1 = num313 | (int)num314;
			_1 ^= -38668552 ^ _1;
			_1 = (_1 - _secretKey[238]) * 665251331;
			return _1;
		}
		case 49:
			_1 = (_1 - _secretKey[172] - _1) * -818173423;
			return _1;
		case 50:
		{
			int num311 = _1 >>> 11;
			uint num312 = (uint)(_1 << 21);
			_1 = num311 | (int)num312;
			_1 ^= -2098495662 ^ _1;
			_1 -= 1412414820 + _secretKey[219];
			return _1;
		}
		case 51:
		{
			int num308 = (_1 - _1) ^ _secretKey[97];
			uint num309 = (uint)num308 >> 10;
			uint num310 = (uint)(num308 << 22);
			_1 = (int)(num309 | num310);
			return _1;
		}
		case 52:
		{
			_1 ^= -21948406 ^ _1;
			int num306 = _1 >>> 24;
			uint num307 = (uint)(_1 << 8);
			_1 = num306 | (int)num307;
			_1 = (_1 - _secretKey[63]) * -99761833;
			return _1;
		}
		case 53:
		{
			int num303 = (_1 - _1) ^ _secretKey[221];
			uint num304 = (uint)num303 >> 7;
			uint num305 = (uint)(num303 << 25);
			_1 = (int)(num304 | num305);
			return _1;
		}
		case 54:
			_1 = (_1 - _secretKey[96] - _1) * -2034360447;
			return _1;
		case 55:
		{
			_1 ^= -1022882984 ^ _1;
			int num301 = _1 >>> 29;
			uint num302 = (uint)(_1 << 3);
			_1 = num301 | (int)num302;
			_1 = (_1 - _secretKey[29]) * -899658607;
			return _1;
		}
		case 56:
		{
			int num299 = _1 >>> 12;
			uint num300 = (uint)(_1 << 20);
			_1 = num299 | (int)num300;
			_1 = (_1 - _secretKey[235]) * 340919493;
			_1 ^= 0x7E7C55EA ^ _1;
			return _1;
		}
		case 57:
		{
			_1 ^= -720824840 ^ _1;
			int num297 = _1 >>> 21;
			uint num298 = (uint)(_1 << 11);
			_1 = num297 | (int)num298;
			_1 -= -503448718 + _secretKey[175];
			return _1;
		}
		case 58:
			_1 = (_1 - _secretKey[231] - _1) * 913639057;
			return _1;
		case 59:
		{
			int num294 = (_1 - _1) ^ _secretKey[75];
			uint num295 = (uint)num294 >> 19;
			uint num296 = (uint)(num294 << 13);
			_1 = (int)(num295 | num296);
			return _1;
		}
		case 60:
		{
			_1 ^= 0x54AED587 ^ _1;
			int num292 = _1 >>> 27;
			uint num293 = (uint)(_1 << 5);
			_1 = num292 | (int)num293;
			_1 = (_1 - _secretKey[171]) * 238093953;
			return _1;
		}
		case 61:
		{
			int num290 = _1 >>> 15;
			uint num291 = (uint)(_1 << 17);
			_1 = num290 | (int)num291;
			_1 = (_1 - _secretKey[84]) * -2096065051;
			_1 ^= 0x516F5E53 ^ _1;
			return _1;
		}
		case 62:
		{
			int num288 = _1 >>> 6;
			uint num289 = (uint)(_1 << 26);
			_1 = num288 | (int)num289;
			_1 ^= -1974823163 ^ _1;
			_1 = (_1 - _secretKey[132]) * 303900345;
			return _1;
		}
		case 63:
		{
			int num285 = (_1 - _1) ^ _secretKey[119];
			uint num286 = (uint)num285 >> 22;
			uint num287 = (uint)(num285 << 10);
			_1 = (int)(num286 | num287);
			return _1;
		}
		case 64:
			_1 = ((_1 ^ 0x4B3DE3D0) - _1) ^ _secretKey[15];
			return _1;
		case 65:
			_1 = ((_1 - 1780280992) ^ _1) - _secretKey[126];
			return _1;
		case 66:
		{
			int num283 = _1 >>> 13;
			uint num284 = (uint)(_1 << 19);
			_1 = num283 | (int)num284;
			_1 ^= -1198162446 ^ _1;
			_1 = (_1 - _secretKey[85]) * 1314512283;
			return _1;
		}
		case 67:
			_1 = (_1 - _secretKey[128] - _1) * 463417823;
			return _1;
		case 68:
		{
			int num280 = (_1 - _1) ^ _secretKey[178];
			uint num281 = (uint)num280 >> 24;
			uint num282 = (uint)(num280 << 8);
			_1 = (int)(num281 | num282);
			return _1;
		}
		case 69:
			_1 = ((_1 ^ 0x6250426C) - _1) ^ _secretKey[61];
			return _1;
		case 70:
		{
			_1 ^= 0x329D5699 ^ _1;
			int num278 = _1 >>> 17;
			uint num279 = (uint)(_1 << 15);
			_1 = num278 | (int)num279;
			_1 = (_1 - _secretKey[83]) * 368180765;
			return _1;
		}
		case 71:
		{
			int num275 = (_1 - _1) ^ _secretKey[169];
			uint num276 = (uint)num275 >> 16;
			uint num277 = (uint)(num275 << 16);
			_1 = (int)(num276 | num277);
			return _1;
		}
		case 72:
		{
			int num273 = _1 >>> 20;
			uint num274 = (uint)(_1 << 12);
			_1 = num273 | (int)num274;
			_1 -= -2092062916 + _secretKey[138];
			_1 ^= 0x3FACC4C4 ^ _1;
			return _1;
		}
		case 73:
			_1 = (_1 - _secretKey[34] - _1) * -495145181;
			return _1;
		case 74:
		{
			_1 ^= -145743337 ^ _1;
			int num271 = _1 >>> 29;
			uint num272 = (uint)(_1 << 3);
			_1 = num271 | (int)num272;
			_1 = (_1 - _secretKey[30]) * 1735064809;
			return _1;
		}
		case 75:
		{
			_1 ^= 0x10BED2D3 ^ _1;
			int num269 = _1 >>> 4;
			uint num270 = (uint)(_1 << 28);
			_1 = num269 | (int)num270;
			_1 = (_1 - _secretKey[142]) * 442035963;
			return _1;
		}
		case 76:
			_1 = (_1 - _secretKey[156] - _1) * -971441783;
			return _1;
		case 77:
		{
			_1 ^= 0x3150155F ^ _1;
			int num267 = _1 >>> 7;
			uint num268 = (uint)(_1 << 25);
			_1 = num267 | (int)num268;
			_1 -= 314625916 + _secretKey[192];
			return _1;
		}
		case 78:
			_1 = (_1 - _secretKey[141] - _1) * -1649657957;
			return _1;
		case 79:
		{
			int num265 = _1 >>> 11;
			uint num266 = (uint)(_1 << 21);
			_1 = num265 | (int)num266;
			_1 ^= -11549173 ^ _1;
			_1 -= 1607953190 + _secretKey[133];
			return _1;
		}
		case 80:
		{
			int num263 = _1 >>> 25;
			uint num264 = (uint)(_1 << 7);
			_1 = num263 | (int)num264;
			_1 -= 687186546 + _secretKey[95];
			_1 ^= -1454482890 ^ _1;
			return _1;
		}
		case 81:
			_1 = ((_1 ^ 0x3091C9A9) - _1) ^ _secretKey[195];
			return _1;
		case 82:
		{
			_1 ^= 0xCB6DB26 ^ _1;
			int num261 = _1 >>> 19;
			uint num262 = (uint)(_1 << 13);
			_1 = num261 | (int)num262;
			_1 -= 1998643542 + _secretKey[171];
			return _1;
		}
		case 83:
		{
			_1 ^= -696314173 ^ _1;
			int num259 = _1 >>> 14;
			uint num260 = (uint)(_1 << 18);
			_1 = num259 | (int)num260;
			_1 -= 542686146 + _secretKey[249];
			return _1;
		}
		case 84:
		{
			_1 ^= 0x7137F27 ^ _1;
			int num257 = _1 >>> 9;
			uint num258 = (uint)(_1 << 23);
			_1 = num257 | (int)num258;
			_1 -= 1734820207 + _secretKey[2];
			return _1;
		}
		case 85:
			_1 = ((_1 ^ 0x5C9BBC9A) - _1) ^ _secretKey[143];
			return _1;
		case 86:
		{
			_1 ^= -1402843691 ^ _1;
			int num255 = _1 >>> 5;
			uint num256 = (uint)(_1 << 27);
			_1 = num255 | (int)num256;
			_1 -= -217984331 + _secretKey[146];
			return _1;
		}
		case 87:
			_1 = (_1 - _secretKey[5] - _1) * -814971689;
			return _1;
		case 88:
		{
			_1 ^= -2044505542 ^ _1;
			int num253 = _1 >>> 28;
			uint num254 = (uint)(_1 << 4);
			_1 = num253 | (int)num254;
			_1 = (_1 - _secretKey[158]) * 681320217;
			return _1;
		}
		case 89:
			_1 = ((_1 - -1213654475) ^ _1) - _secretKey[40];
			return _1;
		case 90:
		{
			int num251 = _1 >>> 6;
			uint num252 = (uint)(_1 << 26);
			_1 = num251 | (int)num252;
			_1 = (_1 - _secretKey[206]) * 583163349;
			_1 ^= -1886972278 ^ _1;
			return _1;
		}
		case 91:
		{
			_1 ^= -979249928 ^ _1;
			int num249 = _1 >>> 23;
			uint num250 = (uint)(_1 << 9);
			_1 = num249 | (int)num250;
			_1 -= -1724625239 + _secretKey[223];
			return _1;
		}
		case 92:
			_1 = ((_1 ^ -1104541704) - _1) ^ _secretKey[83];
			return _1;
		case 93:
			_1 = ((_1 ^ 0x128BC648) - _1) ^ _secretKey[31];
			return _1;
		case 94:
		{
			int num247 = _1 >>> 17;
			uint num248 = (uint)(_1 << 15);
			_1 = num247 | (int)num248;
			_1 = (_1 - _secretKey[176]) * 1535026385;
			_1 ^= 0x6F198F7 ^ _1;
			return _1;
		}
		case 95:
		{
			_1 ^= 0x7F29AEBD ^ _1;
			int num245 = _1 >>> 2;
			uint num246 = (uint)(_1 << 30);
			_1 = num245 | (int)num246;
			_1 = (_1 - _secretKey[87]) * 1779203413;
			return _1;
		}
		case 96:
		{
			_1 ^= 0xD71641D ^ _1;
			int num243 = _1 >>> 16;
			uint num244 = (uint)(_1 << 16);
			_1 = num243 | (int)num244;
			_1 = (_1 - _secretKey[174]) * 521638757;
			return _1;
		}
		case 97:
		{
			_1 ^= -1703839105 ^ _1;
			int num241 = _1 >>> 1;
			uint num242 = (uint)(_1 << 31);
			_1 = num241 | (int)num242;
			_1 = (_1 - _secretKey[175]) * -1131776573;
			return _1;
		}
		case 98:
		{
			int num239 = _1 >>> 15;
			uint num240 = (uint)(_1 << 17);
			_1 = num239 | (int)num240;
			_1 -= -1783079937 + _secretKey[78];
			_1 ^= -447564571 ^ _1;
			return _1;
		}
		case 99:
			_1 = ((_1 ^ -316631669) - _1) ^ _secretKey[111];
			return _1;
		case 100:
		{
			int num237 = _1 >>> 24;
			uint num238 = (uint)(_1 << 8);
			_1 = num237 | (int)num238;
			_1 = (_1 - _secretKey[252]) * 898292471;
			_1 ^= -405694625 ^ _1;
			return _1;
		}
		case 101:
		{
			int num235 = _1 >>> 6;
			uint num236 = (uint)(_1 << 26);
			_1 = num235 | (int)num236;
			_1 ^= -1551058348 ^ _1;
			_1 = (_1 - _secretKey[212]) * -22167815;
			return _1;
		}
		case 102:
			_1 = ((_1 - -853736135) ^ _1) - _secretKey[18];
			return _1;
		case 103:
			_1 = ((_1 - 1321376878) ^ _1) - _secretKey[116];
			return _1;
		case 104:
		{
			_1 ^= 0x2049A51D ^ _1;
			int num233 = _1;
			uint num234 = (uint)_1;
			_1 = num233 | (int)num234;
			_1 = (_1 - _secretKey[7]) * -1964889845;
			return _1;
		}
		case 105:
		{
			_1 ^= 0x4621A084 ^ _1;
			int num231 = _1 >>> 4;
			uint num232 = (uint)(_1 << 28);
			_1 = num231 | (int)num232;
			_1 -= -822594180 + _secretKey[1];
			return _1;
		}
		case 106:
			_1 = ((_1 - -882893600) ^ _1) - _secretKey[110];
			return _1;
		case 107:
		{
			_1 ^= -1566546809 ^ _1;
			int num229 = _1 >>> 23;
			uint num230 = (uint)(_1 << 9);
			_1 = num229 | (int)num230;
			_1 = (_1 - _secretKey[114]) * 406480373;
			return _1;
		}
		case 108:
			_1 = (_1 - _secretKey[97] - _1) * 200608377;
			return _1;
		case 109:
		{
			int num227 = _1 >>> 7;
			uint num228 = (uint)(_1 << 25);
			_1 = num227 | (int)num228;
			_1 -= 1161425930 + _secretKey[43];
			_1 ^= -72794161 ^ _1;
			return _1;
		}
		case 110:
			_1 = ((_1 - -1619543125) ^ _1) - _secretKey[238];
			return _1;
		case 111:
		{
			int num225 = _1 >>> 12;
			uint num226 = (uint)(_1 << 20);
			_1 = num225 | (int)num226;
			_1 -= -1766468683 + _secretKey[241];
			_1 ^= 0x45C3C9F2 ^ _1;
			return _1;
		}
		case 112:
		{
			int num223 = _1 >>> 11;
			uint num224 = (uint)(_1 << 21);
			_1 = num223 | (int)num224;
			_1 ^= 0x1340E252 ^ _1;
			_1 -= 251687012 + _secretKey[219];
			return _1;
		}
		case 113:
			_1 = ((_1 - -1049972438) ^ _1) - _secretKey[97];
			return _1;
		case 114:
		{
			int num221 = _1 >>> 10;
			uint num222 = (uint)(_1 << 22);
			_1 = num221 | (int)num222;
			_1 = (_1 - _secretKey[216]) * 594045631;
			_1 ^= -492239002 ^ _1;
			return _1;
		}
		case 115:
			_1 = ((_1 - -748126329) ^ _1) - _secretKey[221];
			return _1;
		case 116:
		{
			int num219 = _1 >>> 17;
			uint num220 = (uint)(_1 << 15);
			_1 = num219 | (int)num220;
			_1 ^= -5933889 ^ _1;
			_1 -= -441051263 + _secretKey[96];
			return _1;
		}
		case 117:
		{
			_1 ^= 0x206B2EEA ^ _1;
			int num217 = _1 >>> 11;
			uint num218 = (uint)(_1 << 21);
			_1 = num217 | (int)num218;
			_1 = (_1 - _secretKey[88]) * 1253478165;
			return _1;
		}
		case 118:
			_1 = (_1 - _secretKey[140] - _1) * 1897067971;
			return _1;
		case 119:
		{
			int num214 = (_1 - _1) ^ _secretKey[175];
			uint num215 = (uint)num214 >> 18;
			uint num216 = (uint)(num214 << 14);
			_1 = (int)(num215 | num216);
			return _1;
		}
		case 120:
		{
			_1 ^= 0x4D84BCE7 ^ _1;
			int num212 = _1 >>> 16;
			uint num213 = (uint)(_1 << 16);
			_1 = num212 | (int)num213;
			_1 = (_1 - _secretKey[57]) * -927555255;
			return _1;
		}
		case 121:
		{
			int num210 = _1 >>> 1;
			uint num211 = (uint)(_1 << 31);
			_1 = num210 | (int)num211;
			_1 -= 678597707 + _secretKey[119];
			_1 ^= -547380749 ^ _1;
			return _1;
		}
		case 122:
		{
			int num208 = _1 >>> 19;
			uint num209 = (uint)(_1 << 13);
			_1 = num208 | (int)num209;
			_1 = (_1 - _secretKey[191]) * -1394333385;
			_1 ^= 0x28BEEFBB ^ _1;
			return _1;
		}
		case 123:
		{
			int num205 = (_1 - _1) ^ _secretKey[15];
			uint num206 = (uint)num205 >> 20;
			uint num207 = (uint)(num205 << 12);
			_1 = (int)(num206 | num207);
			return _1;
		}
		case 124:
		{
			int num202 = (_1 - _1) ^ _secretKey[132];
			uint num203 = (uint)num202 >> 8;
			uint num204 = (uint)(num202 << 24);
			_1 = (int)(num203 | num204);
			return _1;
		}
		case 125:
			_1 = (_1 - _secretKey[120] - _1) * 412809175;
			return _1;
		case 126:
			_1 = ((_1 - -1374139785) ^ _1) - _secretKey[197];
			return _1;
		case 127:
		{
			int num199 = (_1 - _1) ^ _secretKey[26];
			uint num200 = (uint)num199 >> 15;
			uint num201 = (uint)(num199 << 17);
			_1 = (int)(num200 | num201);
			return _1;
		}
		case 128:
		{
			int num197 = _1 >>> 21;
			uint num198 = (uint)(_1 << 11);
			_1 = num197 | (int)num198;
			_1 -= 723646816 + _secretKey[146];
			_1 ^= 0x545B777E ^ _1;
			return _1;
		}
		case 129:
		{
			_1 ^= 0x7F187A80 ^ _1;
			int num195 = _1 >>> 30;
			uint num196 = (uint)(_1 << 2);
			_1 = num195 | (int)num196;
			_1 -= 1410706317 + _secretKey[165];
			return _1;
		}
		case 130:
		{
			int num193 = _1 >>> 12;
			uint num194 = (uint)(_1 << 20);
			_1 = num193 | (int)num194;
			_1 -= -483221582 + _secretKey[93];
			_1 ^= 0x4B65EFD8 ^ _1;
			return _1;
		}
		case 131:
		{
			int num191 = _1 >>> 17;
			uint num192 = (uint)(_1 << 15);
			_1 = num191 | (int)num192;
			_1 ^= 0x5B4D8553 ^ _1;
			_1 -= -1872731835 + _secretKey[53];
			return _1;
		}
		case 132:
		{
			int num189 = _1 >>> 10;
			uint num190 = (uint)(_1 << 22);
			_1 = num189 | (int)num190;
			_1 ^= 0x12475CA9 ^ _1;
			_1 -= 264114638 + _secretKey[240];
			return _1;
		}
		case 133:
		{
			_1 ^= -1266414649 ^ _1;
			int num187 = _1 >>> 20;
			uint num188 = (uint)(_1 << 12);
			_1 = num187 | (int)num188;
			_1 -= 824712252 + _secretKey[138];
			return _1;
		}
		case 134:
		{
			_1 ^= 0x7F2E3F1E ^ _1;
			int num185 = _1 >>> 25;
			uint num186 = (uint)(_1 << 7);
			_1 = num185 | (int)num186;
			_1 -= -766337246 + _secretKey[35];
			return _1;
		}
		case 135:
		{
			int num183 = _1 >>> 14;
			uint num184 = (uint)(_1 << 18);
			_1 = num183 | (int)num184;
			_1 ^= 0x64590332 ^ _1;
			_1 -= -1997614825 + _secretKey[165];
			return _1;
		}
		case 136:
		{
			int num181 = _1 >>> 28;
			uint num182 = (uint)(_1 << 4);
			_1 = num181 | (int)num182;
			_1 ^= -1305042504 ^ _1;
			_1 = (_1 - _secretKey[57]) * 949096539;
			return _1;
		}
		case 137:
		{
			int num178 = (_1 - _1) ^ _secretKey[192];
			uint num179 = (uint)num178 >> 28;
			uint num180 = (uint)(num178 << 4);
			_1 = (int)(num179 | num180);
			return _1;
		}
		case 138:
			_1 = ((_1 ^ 0x663C3A5F) - _1) ^ _secretKey[135];
			return _1;
		case 139:
			_1 = (_1 - _secretKey[79] - _1) * -307106491;
			return _1;
		case 140:
		{
			_1 ^= 0x300F77A2 ^ _1;
			int num176 = _1 >>> 11;
			uint num177 = (uint)(_1 << 21);
			_1 = num176 | (int)num177;
			_1 -= -408450171 + _secretKey[11];
			return _1;
		}
		case 141:
			_1 = ((_1 - -433941646) ^ _1) - _secretKey[95];
			return _1;
		case 142:
		{
			int num174 = _1 >>> 26;
			uint num175 = (uint)(_1 << 6);
			_1 = num174 | (int)num175;
			_1 ^= 0x7F1AEFC3 ^ _1;
			_1 -= 1775820811 + _secretKey[169];
			return _1;
		}
		case 143:
		{
			int num172 = _1 >>> 2;
			uint num173 = (uint)(_1 << 30);
			_1 = num172 | (int)num173;
			_1 ^= 0x6CF7226 ^ _1;
			_1 = (_1 - _secretKey[19]) * 1566112771;
			return _1;
		}
		case 144:
		{
			_1 ^= -1181275232 ^ _1;
			int num170 = _1 >>> 3;
			uint num171 = (uint)(_1 << 29);
			_1 = num170 | (int)num171;
			_1 -= -650723591 + _secretKey[206];
			return _1;
		}
		case 145:
			_1 = (_1 - _secretKey[169] - _1) * 39803307;
			return _1;
		case 146:
			_1 = ((_1 ^ -1297404981) - _1) ^ _secretKey[154];
			return _1;
		case 147:
		{
			_1 ^= 0x2FC92085 ^ _1;
			int num168 = _1 >>> 18;
			uint num169 = (uint)(_1 << 14);
			_1 = num168 | (int)num169;
			_1 = (_1 - _secretKey[181]) * -1217833329;
			return _1;
		}
		case 148:
		{
			int num166 = _1 >>> 29;
			uint num167 = (uint)(_1 << 3);
			_1 = num166 | (int)num167;
			_1 ^= 0x5D662B05 ^ _1;
			_1 -= -1933121809 + _secretKey[230];
			return _1;
		}
		case 149:
		{
			int num163 = (_1 - _1) ^ _secretKey[188];
			uint num164 = (uint)num163 >> 30;
			uint num165 = (uint)(num163 << 2);
			_1 = (int)(num164 | num165);
			return _1;
		}
		case 150:
		{
			int num160 = (_1 - _1) ^ _secretKey[53];
			uint num161 = (uint)num160 >> 30;
			uint num162 = (uint)(num160 << 2);
			_1 = (int)(num161 | num162);
			return _1;
		}
		case 151:
			_1 = ((_1 - -2119615805) ^ _1) - _secretKey[138];
			return _1;
		case 152:
		{
			_1 ^= 0xD30A7A9 ^ _1;
			int num158 = _1 >>> 16;
			uint num159 = (uint)(_1 << 16);
			_1 = num158 | (int)num159;
			_1 = (_1 - _secretKey[102]) * -1630338257;
			return _1;
		}
		case 153:
		{
			_1 ^= 0x589D6CF8 ^ _1;
			int num156 = _1 >>> 13;
			uint num157 = (uint)(_1 << 19);
			_1 = num156 | (int)num157;
			_1 = (_1 - _secretKey[248]) * -1360595481;
			return _1;
		}
		case 154:
			_1 = (_1 - _secretKey[72] - _1) * 1812161233;
			return _1;
		case 155:
		{
			_1 ^= -81016400 ^ _1;
			int num154 = _1 >>> 17;
			uint num155 = (uint)(_1 << 15);
			_1 = num154 | (int)num155;
			_1 = (_1 - _secretKey[247]) * -47344461;
			return _1;
		}
		case 156:
		{
			_1 ^= -1187848798 ^ _1;
			int num152 = _1 >>> 23;
			uint num153 = (uint)(_1 << 9);
			_1 = num152 | (int)num153;
			_1 = (_1 - _secretKey[252]) * -1858496529;
			return _1;
		}
		case 157:
		{
			int num150 = _1 >>> 16;
			uint num151 = (uint)(_1 << 16);
			_1 = num150 | (int)num151;
			_1 ^= 0x46AFA5AE ^ _1;
			_1 -= 605454035 + _secretKey[108];
			return _1;
		}
		case 158:
		{
			int num148 = _1 >>> 1;
			uint num149 = (uint)(_1 << 31);
			_1 = num148 | (int)num149;
			_1 ^= -451761745 ^ _1;
			_1 -= 2112611413 + _secretKey[235];
			return _1;
		}
		case 159:
			_1 = ((_1 ^ 0x62FC395A) - _1) ^ _secretKey[229];
			return _1;
		case 160:
		{
			_1 ^= -431219573 ^ _1;
			int num146 = _1 >>> 31;
			uint num147 = (uint)(_1 << 1);
			_1 = num146 | (int)num147;
			_1 = (_1 - _secretKey[111]) * 1706905775;
			return _1;
		}
		case 161:
		{
			int num144 = _1 >>> 28;
			uint num145 = (uint)(_1 << 4);
			_1 = num144 | (int)num145;
			_1 = (_1 - _secretKey[198]) * -580820577;
			_1 ^= 0x62E151D5 ^ _1;
			return _1;
		}
		case 162:
		{
			_1 ^= 0x2451BB54 ^ _1;
			int num142 = _1 >>> 20;
			uint num143 = (uint)(_1 << 12);
			_1 = num142 | (int)num143;
			_1 -= -1278798944 + _secretKey[72];
			return _1;
		}
		case 163:
		{
			int num140 = _1 >>> 26;
			uint num141 = (uint)(_1 << 6);
			_1 = num140 | (int)num141;
			_1 ^= -1055021038 ^ _1;
			_1 = (_1 - _secretKey[57]) * -620746171;
			return _1;
		}
		case 164:
		{
			int num138 = _1 >>> 7;
			uint num139 = (uint)(_1 << 25);
			_1 = num138 | (int)num139;
			_1 ^= 0x52CF29A3 ^ _1;
			_1 = (_1 - _secretKey[225]) * 2035776477;
			return _1;
		}
		case 165:
		{
			int num136 = _1 >>> 1;
			uint num137 = (uint)(_1 << 31);
			_1 = num136 | (int)num137;
			_1 -= -1939584600 + _secretKey[124];
			_1 ^= 0x12F4F61D ^ _1;
			return _1;
		}
		case 166:
		{
			int num134 = _1 >>> 14;
			uint num135 = (uint)(_1 << 18);
			_1 = num134 | (int)num135;
			_1 ^= 0x7A0BC1E0 ^ _1;
			_1 = (_1 - _secretKey[184]) * -748679859;
			return _1;
		}
		case 167:
			_1 = ((_1 ^ -312123044) - _1) ^ _secretKey[114];
			return _1;
		case 168:
		{
			int num132 = _1 >>> 1;
			uint num133 = (uint)(_1 << 31);
			_1 = num132 | (int)num133;
			_1 ^= -1299860280 ^ _1;
			_1 -= 1897551751 + _secretKey[139];
			return _1;
		}
		case 169:
		{
			int num129 = (_1 - _1) ^ _secretKey[10];
			uint num130 = (uint)num129 >> 15;
			uint num131 = (uint)(num129 << 17);
			_1 = (int)(num130 | num131);
			return _1;
		}
		case 170:
			_1 = (_1 - _secretKey[60] - _1) * 609589815;
			return _1;
		case 171:
		{
			int num127 = _1 >>> 21;
			uint num128 = (uint)(_1 << 11);
			_1 = num127 | (int)num128;
			_1 = (_1 - _secretKey[242]) * 893240649;
			_1 ^= 0x30EEC0EE ^ _1;
			return _1;
		}
		case 172:
			_1 = ((_1 ^ 0x36E71DAC) - _1) ^ _secretKey[89];
			return _1;
		case 173:
			_1 = ((_1 - -1261901861) ^ _1) - _secretKey[82];
			return _1;
		case 174:
		{
			_1 ^= -1758870671 ^ _1;
			int num125 = _1 >>> 1;
			uint num126 = (uint)(_1 << 31);
			_1 = num125 | (int)num126;
			_1 = (_1 - _secretKey[42]) * -1163763527;
			return _1;
		}
		case 175:
		{
			int num123 = _1 >>> 14;
			uint num124 = (uint)(_1 << 18);
			_1 = num123 | (int)num124;
			_1 -= 1254595032 + _secretKey[10];
			_1 ^= -99371457 ^ _1;
			return _1;
		}
		case 176:
		{
			int num121 = _1;
			uint num122 = (uint)_1;
			_1 = num121 | (int)num122;
			_1 ^= -2036462975 ^ _1;
			_1 -= 1901168605 + _secretKey[131];
			return _1;
		}
		case 177:
		{
			_1 ^= -805817000 ^ _1;
			int num119 = _1 >>> 29;
			uint num120 = (uint)(_1 << 3);
			_1 = num119 | (int)num120;
			_1 = (_1 - _secretKey[29]) * -1809334639;
			return _1;
		}
		case 178:
		{
			int num117 = _1 >>> 12;
			uint num118 = (uint)(_1 << 20);
			_1 = num117 | (int)num118;
			_1 ^= 0x2D7405EB ^ _1;
			_1 -= 28490730 + _secretKey[13];
			return _1;
		}
		case 179:
		{
			int num115 = _1 >>> 24;
			uint num116 = (uint)(_1 << 8);
			_1 = num115 | (int)num116;
			_1 -= -41308497 + _secretKey[85];
			_1 ^= 0x6C013972 ^ _1;
			return _1;
		}
		case 180:
			_1 = ((_1 ^ 0x5D337070) - _1) ^ _secretKey[231];
			return _1;
		case 181:
		{
			_1 ^= -1148350591 ^ _1;
			int num113 = _1 >>> 23;
			uint num114 = (uint)(_1 << 9);
			_1 = num113 | (int)num114;
			_1 -= -542613261 + _secretKey[75];
			return _1;
		}
		case 182:
		{
			int num111 = _1 >>> 19;
			uint num112 = (uint)(_1 << 13);
			_1 = num111 | (int)num112;
			_1 ^= 0x6DD636BF ^ _1;
			_1 -= 1462569147 + _secretKey[135];
			return _1;
		}
		case 183:
		{
			int num109 = _1 >>> 8;
			uint num110 = (uint)(_1 << 24);
			_1 = num109 | (int)num110;
			_1 ^= -159244912 ^ _1;
			_1 = (_1 - _secretKey[15]) * -663204867;
			return _1;
		}
		case 184:
		{
			int num106 = (_1 - _1) ^ _secretKey[230];
			uint num107 = (uint)num106 >> 5;
			uint num108 = (uint)(num106 << 27);
			_1 = (int)(num107 | num108);
			return _1;
		}
		case 185:
		{
			_1 ^= 0x489FBDD0 ^ _1;
			int num104 = _1 >>> 5;
			uint num105 = (uint)(_1 << 27);
			_1 = num104 | (int)num105;
			_1 -= 45305078 + _secretKey[119];
			return _1;
		}
		case 186:
		{
			int num102 = _1;
			uint num103 = (uint)_1;
			_1 = num102 | (int)num103;
			_1 ^= 0x21CD427E ^ _1;
			_1 -= 148564506 + _secretKey[160];
			return _1;
		}
		case 187:
		{
			int num99 = (_1 - _1) ^ _secretKey[242];
			uint num100 = (uint)num99 >> 21;
			uint num101 = (uint)(num99 << 11);
			_1 = (int)(num100 | num101);
			return _1;
		}
		case 188:
		{
			_1 ^= 0x2B878960 ^ _1;
			int num97 = _1;
			uint num98 = (uint)_1;
			_1 = num97 | (int)num98;
			_1 = (_1 - _secretKey[30]) * -1488719571;
			return _1;
		}
		case 189:
		{
			int num94 = (_1 - _1) ^ _secretKey[93];
			uint num95 = (uint)num94 >> 18;
			uint num96 = (uint)(num94 << 14);
			_1 = (int)(num95 | num96);
			return _1;
		}
		case 190:
		{
			int num91 = (_1 - _1) ^ _secretKey[69];
			uint num92 = (uint)num91 >> 29;
			uint num93 = (uint)(num91 << 3);
			_1 = (int)(num92 | num93);
			return _1;
		}
		case 191:
		{
			int num89 = _1 >>> 14;
			uint num90 = (uint)(_1 << 18);
			_1 = num89 | (int)num90;
			_1 = (_1 - _secretKey[153]) * 1590990225;
			_1 ^= 0x57DD0C53 ^ _1;
			return _1;
		}
		case 192:
			_1 = ((_1 - 1345231273) ^ _1) - _secretKey[170];
			return _1;
		case 193:
		{
			int num86 = (_1 - _1) ^ _secretKey[138];
			uint num87 = (uint)num86 >> 28;
			uint num88 = (uint)(num86 << 4);
			_1 = (int)(num87 | num88);
			return _1;
		}
		case 194:
		{
			_1 ^= -1086752221 ^ _1;
			int num84 = _1 >>> 2;
			uint num85 = (uint)(_1 << 30);
			_1 = num84 | (int)num85;
			_1 -= -1649692985 + _secretKey[138];
			return _1;
		}
		case 195:
		{
			int num82 = _1 >>> 5;
			uint num83 = (uint)(_1 << 27);
			_1 = num82 | (int)num83;
			_1 = (_1 - _secretKey[23]) * -718602987;
			_1 ^= 0xCE5661E ^ _1;
			return _1;
		}
		case 196:
		{
			int num80 = _1 >>> 25;
			uint num81 = (uint)(_1 << 7);
			_1 = num80 | (int)num81;
			_1 -= -922639548 + _secretKey[211];
			_1 ^= 0x677B2A8E ^ _1;
			return _1;
		}
		case 197:
		{
			int num78 = _1;
			uint num79 = (uint)_1;
			_1 = num78 | (int)num79;
			_1 -= -1729078426 + _secretKey[124];
			_1 ^= -1590872932 ^ _1;
			return _1;
		}
		case 198:
		{
			int num76 = _1 >>> 13;
			uint num77 = (uint)(_1 << 19);
			_1 = num76 | (int)num77;
			_1 ^= 0x7D3FBC93 ^ _1;
			_1 -= -2086916257 + _secretKey[135];
			return _1;
		}
		case 199:
			_1 = ((_1 ^ -1188487898) - _1) ^ _secretKey[133];
			return _1;
		case 200:
			_1 = (_1 - _secretKey[162] - _1) * -1592735389;
			return _1;
		case 201:
		{
			int num74 = _1 >>> 11;
			uint num75 = (uint)(_1 << 21);
			_1 = num74 | (int)num75;
			_1 -= -1882888353 + _secretKey[153];
			_1 ^= 0x7C6F8472 ^ _1;
			return _1;
		}
		case 202:
		{
			_1 ^= -1855365205 ^ _1;
			int num72 = _1 >>> 22;
			uint num73 = (uint)(_1 << 10);
			_1 = num72 | (int)num73;
			_1 = (_1 - _secretKey[58]) * -1429384213;
			return _1;
		}
		case 203:
			_1 = (_1 - _secretKey[66] - _1) * 180652695;
			return _1;
		case 204:
		{
			int num70 = _1;
			uint num71 = (uint)_1;
			_1 = num70 | (int)num71;
			_1 ^= 0x637AC0C3 ^ _1;
			_1 = (_1 - _secretKey[206]) * 715760713;
			return _1;
		}
		case 205:
			_1 = (_1 - _secretKey[169] - _1) * -19415893;
			return _1;
		case 206:
		{
			int num68 = _1 >>> 14;
			uint num69 = (uint)(_1 << 18);
			_1 = num68 | (int)num69;
			_1 = (_1 - _secretKey[143]) * 408562579;
			_1 ^= -387621173 ^ _1;
			return _1;
		}
		case 207:
			_1 = ((_1 ^ -1302837102) - _1) ^ _secretKey[133];
			return _1;
		case 208:
		{
			int num66 = _1 >>> 29;
			uint num67 = (uint)(_1 << 3);
			_1 = num66 | (int)num67;
			_1 = (_1 - _secretKey[5]) * 199587543;
			_1 ^= 0x47A2F1EF ^ _1;
			return _1;
		}
		case 209:
			_1 = ((_1 - -1698116194) ^ _1) - _secretKey[188];
			return _1;
		case 210:
		{
			int num64 = _1 >>> 3;
			uint num65 = (uint)(_1 << 29);
			_1 = num64 | (int)num65;
			_1 -= -5412811 + _secretKey[40];
			_1 ^= 0x38F8C67E ^ _1;
			return _1;
		}
		case 211:
		{
			int num62 = _1 >>> 16;
			uint num63 = (uint)(_1 << 16);
			_1 = num62 | (int)num63;
			_1 ^= -261186202 ^ _1;
			_1 = (_1 - _secretKey[206]) * 250403797;
			return _1;
		}
		case 212:
			_1 = ((_1 ^ 0x56803EDF) - _1) ^ _secretKey[215];
			return _1;
		case 213:
			_1 = ((_1 - -48271475) ^ _1) - _secretKey[248];
			return _1;
		case 214:
		{
			_1 ^= 0x10BB357B ^ _1;
			int num60 = _1 >>> 31;
			uint num61 = (uint)(_1 << 1);
			_1 = num60 | (int)num61;
			_1 = (_1 - _secretKey[72]) * -1743417391;
			return _1;
		}
		case 215:
		{
			_1 ^= -1507466225 ^ _1;
			int num58 = _1 >>> 17;
			uint num59 = (uint)(_1 << 15);
			_1 = num58 | (int)num59;
			_1 = (_1 - _secretKey[176]) * -795921711;
			return _1;
		}
		case 216:
		{
			int num55 = (_1 - _1) ^ _secretKey[162];
			uint num56 = (uint)num55 >> 23;
			uint num57 = (uint)(num55 << 9);
			_1 = (int)(num56 | num57);
			return _1;
		}
		case 217:
			_1 = ((_1 ^ -1329546797) - _1) ^ _secretKey[108];
			return _1;
		case 218:
		{
			int num53 = _1 >>> 11;
			uint num54 = (uint)(_1 << 21);
			_1 = num53 | (int)num54;
			_1 -= 1710889501 + _secretKey[85];
			_1 ^= 0x32746930 ^ _1;
			return _1;
		}
		case 219:
			_1 = ((_1 ^ -339712479) - _1) ^ _secretKey[127];
			return _1;
		case 220:
		{
			int num51 = _1 >>> 15;
			uint num52 = (uint)(_1 << 17);
			_1 = num51 | (int)num52;
			_1 -= -308188673 + _secretKey[78];
			_1 ^= -1008587035 ^ _1;
			return _1;
		}
		case 221:
			_1 = (_1 - _secretKey[111] - _1) * 773277731;
			return _1;
		case 222:
			_1 = (_1 - _secretKey[198] - _1) * 1149219487;
			return _1;
		case 223:
			_1 = ((_1 - -449129672) ^ _1) - _secretKey[160];
			return _1;
		case 224:
		{
			int num49 = _1 >>> 12;
			uint num50 = (uint)(_1 << 20);
			_1 = num49 | (int)num50;
			_1 ^= -180027834 ^ _1;
			_1 = (_1 - _secretKey[84]) * 102372989;
			return _1;
		}
		case 225:
			_1 = ((_1 ^ 0x38631B12) - _1) ^ _secretKey[58];
			return _1;
		case 226:
		{
			_1 ^= 0x50865707 ^ _1;
			int num47 = _1 >>> 3;
			uint num48 = (uint)(_1 << 29);
			_1 = num47 | (int)num48;
			_1 -= 694016884 + _secretKey[225];
			return _1;
		}
		case 227:
		{
			_1 ^= 0x6426A001 ^ _1;
			int num45 = _1 >>> 28;
			uint num46 = (uint)(_1 << 4);
			_1 = num45 | (int)num46;
			_1 -= -870643939 + _secretKey[168];
			return _1;
		}
		case 228:
		{
			int num42 = (_1 - _1) ^ _secretKey[184];
			uint num43 = (uint)num42 >> 4;
			uint num44 = (uint)(num42 << 28);
			_1 = (int)(num43 | num44);
			return _1;
		}
		case 229:
		{
			_1 ^= -1727043214 ^ _1;
			int num40 = _1 >>> 28;
			uint num41 = (uint)(_1 << 4);
			_1 = num40 | (int)num41;
			_1 -= 1785715822 + _secretKey[199];
			return _1;
		}
		case 230:
			_1 = ((_1 ^ -1277148537) - _1) ^ _secretKey[139];
			return _1;
		case 231:
		{
			int num38 = _1 >>> 10;
			uint num39 = (uint)(_1 << 22);
			_1 = num38 | (int)num39;
			_1 ^= 0x73AF61CF ^ _1;
			_1 = (_1 - _secretKey[226]) * -528829791;
			return _1;
		}
		case 232:
		{
			int num36 = _1 >>> 14;
			uint num37 = (uint)(_1 << 18);
			_1 = num36 | (int)num37;
			_1 = (_1 - _secretKey[171]) * 1486956053;
			_1 ^= -879839609 ^ _1;
			return _1;
		}
		case 233:
			_1 = ((_1 - 328489970) ^ _1) - _secretKey[181];
			return _1;
		case 234:
			_1 = (_1 - _secretKey[89] - _1) * -1387476699;
			return _1;
		case 235:
		{
			int num34 = _1 >>> 8;
			uint num35 = (uint)(_1 << 24);
			_1 = num34 | (int)num35;
			_1 -= -1977097134 + _secretKey[203];
			_1 ^= 0x4CE3D6DB ^ _1;
			return _1;
		}
		case 236:
			_1 = ((_1 - 1890859361) ^ _1) - _secretKey[113];
			return _1;
		case 237:
		{
			_1 ^= 0x557F69CE ^ _1;
			int num32 = _1 >>> 10;
			uint num33 = (uint)(_1 << 22);
			_1 = num32 | (int)num33;
			_1 -= 1045620543 + _secretKey[216];
			return _1;
		}
		case 238:
		{
			int num30 = _1;
			uint num31 = (uint)_1;
			_1 = num30 | (int)num31;
			_1 ^= 0x5EDA0181 ^ _1;
			_1 -= -1706485027 + _secretKey[131];
			return _1;
		}
		case 239:
		{
			int num28 = _1 >>> 24;
			uint num29 = (uint)(_1 << 8);
			_1 = num28 | (int)num29;
			_1 ^= 0x429E4A3D ^ _1;
			_1 -= 1271081841 + _secretKey[29];
			return _1;
		}
		case 240:
		{
			int num26 = _1 >>> 12;
			uint num27 = (uint)(_1 << 20);
			_1 = num26 | (int)num27;
			_1 = (_1 - _secretKey[235]) * 1588287429;
			_1 ^= -842525462 ^ _1;
			return _1;
		}
		case 241:
			_1 = ((_1 - 1030822002) ^ _1) - _secretKey[175];
			return _1;
		case 242:
		{
			_1 ^= 0x3064F2E7 ^ _1;
			int num24 = _1 >>> 16;
			uint num25 = (uint)(_1 << 16);
			_1 = num24 | (int)num25;
			_1 = (_1 - _secretKey[57]) * 769862473;
			return _1;
		}
		case 243:
		{
			_1 ^= -1258702719 ^ _1;
			int num22 = _1 >>> 23;
			uint num23 = (uint)(_1 << 9);
			_1 = num22 | (int)num23;
			_1 -= 656680947 + _secretKey[75];
			return _1;
		}
		case 244:
		{
			int num20 = _1 >>> 19;
			uint num21 = (uint)(_1 << 13);
			_1 = num20 | (int)num21;
			_1 = (_1 - _secretKey[191]) * -883345609;
			_1 ^= 0x569A5BB ^ _1;
			return _1;
		}
		case 245:
		{
			_1 ^= 0x5ED4688 ^ _1;
			int num18 = _1 >>> 16;
			uint num19 = (uint)(_1 << 16);
			_1 = num18 | (int)num19;
			_1 -= -532913580 + _secretKey[15];
			return _1;
		}
		case 246:
		{
			int num16 = _1 >>> 22;
			uint num17 = (uint)(_1 << 10);
			_1 = num16 | (int)num17;
			_1 ^= 0x57B6D078 ^ _1;
			_1 = (_1 - _secretKey[230]) * -599880499;
			return _1;
		}
		case 247:
		{
			int num14 = _1 >>> 26;
			uint num15 = (uint)(_1 << 6);
			_1 = num14 | (int)num15;
			_1 = (_1 - _secretKey[15]) * -1447936463;
			_1 ^= 0x73B5FAC5 ^ _1;
			return _1;
		}
		case 248:
		{
			_1 ^= 0x79E59D55 ^ _1;
			int num12 = _1 >>> 18;
			uint num13 = (uint)(_1 << 14);
			_1 = num12 | (int)num13;
			_1 -= 883137918 + _secretKey[96];
			return _1;
		}
		case 249:
		{
			int num9 = (_1 - _1) ^ _secretKey[165];
			uint num10 = (uint)num9 >> 13;
			uint num11 = (uint)(num9 << 19);
			_1 = (int)(num10 | num11);
			return _1;
		}
		case 250:
			_1 = ((_1 - -394947456) ^ _1) - _secretKey[96];
			return _1;
		case 251:
		{
			int num6 = (_1 - _1) ^ _secretKey[93];
			uint num7 = (uint)num6 >> 18;
			uint num8 = (uint)(num6 << 14);
			_1 = (int)(num7 | num8);
			return _1;
		}
		case 252:
			_1 = ((_1 - 1917332797) ^ _1) - _secretKey[69];
			return _1;
		case 253:
		{
			int num4 = _1 >>> 14;
			uint num5 = (uint)(_1 << 18);
			_1 = num4 | (int)num5;
			_1 ^= -1509317223 ^ _1;
			_1 -= 1006809939 + _secretKey[113];
			return _1;
		}
		case 254:
		{
			int num = (_1 - _1) ^ _secretKey[170];
			uint num2 = (uint)num >> 9;
			uint num3 = (uint)(num << 23);
			_1 = (int)(num2 | num3);
			return _1;
		}
		case 255:
			_1 = ((_1 - 683715132) ^ _1) - _secretKey[138];
			return _1;
		default:
			throw new Exception($"Invalid opCode:{_1}");
		}
	}
}
