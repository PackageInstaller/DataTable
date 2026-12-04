using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LogicServerTestModule : Singleton<LogicServerTestModule>, CNetLogicServerTest, INetClientModule
{
	private int test_counter;

	private int upload_counter;

	private int notify_counter;

	public static CNetLogicServerTest NetCore => Singleton<LogicServerTestModule>.Instance;

	private LogicServerTestModule()
	{
	}

	private async UniTaskVoid TestSend()
	{
		await UniTask.Delay(3000);
		CNetLogicServerTest.TestCountResultData testCountResultData;
		while (true)
		{
			await UniTask.Delay(100);
			if (Singleton<LogicServerModule>.Instance.CurrSession != null)
			{
				if (UnityEngine.Random.Range(0f, 1f) < 0f && Singleton<LogicServerModule>.Instance.CurrSession.IsAvailable)
				{
					Singleton<LogicServerModule>.Instance.CurrSession.Disconnect();
				}
				testCountResultData = await NetCore.CS_testCount(++test_counter);
				if (testCountResultData.IsSuccess && testCountResultData.count != test_counter)
				{
					break;
				}
				if (UnityEngine.Random.Range(0f, 1f) < 0f && Singleton<LogicServerModule>.Instance.CurrSession.IsAvailable)
				{
					Singleton<LogicServerModule>.Instance.CurrSession.Disconnect();
				}
			}
		}
		throw new Exception($"CS_testCount error, now counter = {test_counter}, result.count = {testCountResultData.count}");
	}

	private async UniTaskVoid TestUpload()
	{
		await UniTask.Delay(3000);
		while (true)
		{
			await UniTask.Delay(100);
			if (Singleton<LogicServerModule>.Instance.CurrSession != null)
			{
				NetCore.CS_uploadCount(++upload_counter);
			}
		}
	}

	void CNetLogicServerTest.SC_notifyCount(ISession session, int count)
	{
		if (++notify_counter != count)
		{
			throw new Exception($"SC_notifyCount error, now counter = {notify_counter}, count = {count}");
		}
	}

	public async UniTaskVoid TestNetSend()
	{
		await UniTask.Delay(6000);
		sbyte b = 123;
		byte[] array = new byte[4] { 124, 234, 0, 99 };
		List<byte[]> list = new List<byte[]>();
		list.Add(array);
		Dictionary<int, byte[]> dictionary = new Dictionary<int, byte[]>();
		dictionary.Add(1, array);
		uint a = 3000000000u;
		byte a2 = 245;
		ushort a3 = ushort.MaxValue;
		string text = "test";
		int num = int.MaxValue;
		float num2 = float.MaxValue;
		double num3 = double.MaxValue;
		long num4 = long.MaxValue;
		bool flag = true;
		_ = num2 / 2f;
		List<string> list2 = null;
		List<int> list3 = new List<int> { num, num };
		List<float> list4 = new List<float> { num2, num2 };
		List<double> list5 = new List<double> { num3, num3 };
		List<long> list6 = new List<long> { num4, num4 };
		List<bool> list7 = new List<bool> { flag, flag };
		Dictionary<int, string> dictionary2 = null;
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>
		{
			{ num, num },
			{
				num / 2,
				num
			}
		};
		Dictionary<int, float> dictionary4 = new Dictionary<int, float>
		{
			{ num, num2 },
			{
				num / 2,
				num2
			}
		};
		Dictionary<int, double> dictionary5 = new Dictionary<int, double>
		{
			{ num, num3 },
			{
				num / 2,
				num3
			}
		};
		Dictionary<int, long> dictionary6 = new Dictionary<int, long>
		{
			{ num, num4 },
			{
				num / 2,
				num4
			}
		};
		Dictionary<int, bool> dictionary7 = new Dictionary<int, bool>
		{
			{ num, flag },
			{
				num / 2,
				flag
			}
		};
		Dictionary<string, int> dictionary8 = new Dictionary<string, int>
		{
			{ text, num },
			{
				text + "1",
				num
			}
		};
		Dictionary<float, int> dictionary9 = new Dictionary<float, int>
		{
			{ num2, num },
			{
				num2 / 2f,
				num
			}
		};
		Dictionary<double, int> dictionary10 = new Dictionary<double, int>
		{
			{ num3, num },
			{
				num3 / 2.0,
				num
			}
		};
		Dictionary<long, int> dictionary11 = new Dictionary<long, int>
		{
			{ num4, num },
			{
				num4 / 2,
				num
			}
		};
		Dictionary<bool, int> dictionary12 = new Dictionary<bool, int>
		{
			{ true, num },
			{ false, num }
		};
		TestPOD2 testPOD = new TestPOD2();
		testPOD.bx = false;
		testPOD.d = double.MinValue;
		testPOD.l = long.MinValue;
		testPOD.f = float.MinValue;
		testPOD.testEnum = TestEnum.b;
		TestPOD1 testPOD2 = new TestPOD1();
		testPOD2.unsafe_sList = list2;
		testPOD2.unsafe_iList = list3;
		testPOD2.unsafe_fList = list4;
		testPOD2.unsafe_dList = list5;
		testPOD2.unsafe_lList = list6;
		testPOD2.unsafe_bList = list7;
		testPOD2.unsafe_isMap = dictionary2;
		testPOD2.unsafe_iiMap = dictionary3;
		testPOD2.unsafe_ifMap = dictionary4;
		testPOD2.unsafe_idMap = dictionary5;
		testPOD2.unsafe_ilMap = dictionary6;
		testPOD2.unsafe_ibMap = dictionary7;
		testPOD2.unsafe_siMap = dictionary8;
		testPOD2.unsafe_fiMap = dictionary9;
		testPOD2.unsafe_diMap = dictionary10;
		testPOD2.unsafe_liMap = dictionary11;
		testPOD2.unsafe_biMap = dictionary12;
		testPOD2.pod2 = testPOD;
		testPOD2.unsafe_pod2List = null;
		testPOD2.unsafe_pod2iMap = null;
		testPOD2.unsafe_ipod2Map = null;
		TestPOD testPOD3 = new TestPOD();
		testPOD3.pod1 = testPOD2;
		testPOD3.unsafe_pod1List = new List<TestPOD1> { testPOD2 };
		testPOD3.unsafe_pod1iMap = new Dictionary<TestPOD1, int> { { testPOD2, 1 } };
		testPOD3.unsafe_ipod1Map = new Dictionary<int, TestPOD1> { { 1, testPOD2 } };
		List<TestPOD> podList = new List<TestPOD> { testPOD3 };
		Dictionary<int, TestPOD> ipodMap = new Dictionary<int, TestPOD> { { 1, testPOD3 } };
		Dictionary<TestPOD, int> podiMap = new Dictionary<TestPOD, int> { { testPOD3, 2 } };
		await NetCore.CS_test(TestEnum.a, b, array, list, dictionary, a, a2, a3, text, num, num2, num3, num4, flag, testPOD3, list2, list3, list4, list5, list6, list7, dictionary2, dictionary3, dictionary4, dictionary5, dictionary6, dictionary7, dictionary8, dictionary9, dictionary10, dictionary11, dictionary12, podList, ipodMap, podiMap);
	}

	ISession CNetLogicServerTest.GetSession()
	{
		return Singleton<LogicServerModule>.Instance.CurrSession;
	}
}
