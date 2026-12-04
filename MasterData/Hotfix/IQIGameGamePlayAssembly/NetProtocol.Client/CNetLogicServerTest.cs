using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetLogicServerTest : INetClientModule
{
	public struct TestCountResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public int count;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1001004;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.testCountResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	public struct NotifyCountData : IReceiveMessage, IMessage
	{
		public int count;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1001005;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.notifyCount");
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	public struct TestResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public TestEnum testEnum;

		public sbyte b0;

		public byte[] a0;

		public List<byte[]> a00;

		public Dictionary<int, byte[]> a000;

		public uint a1;

		public byte a2;

		public ushort a3;

		public string s;

		public int ix;

		public float f;

		public double d;

		public long l;

		public bool bx;

		public TestPOD pod;

		public List<string> sList;

		public List<int> iList;

		public List<float> fList;

		public List<double> dList;

		public List<long> lList;

		public List<bool> bList;

		public Dictionary<int, string> isMap;

		public Dictionary<int, int> iiMap;

		public Dictionary<int, float> ifMap;

		public Dictionary<int, double> idMap;

		public Dictionary<int, long> ilMap;

		public Dictionary<int, bool> ibMap;

		public Dictionary<string, int> siMap;

		public Dictionary<float, int> fiMap;

		public Dictionary<double, int> diMap;

		public Dictionary<long, int> liMap;

		public Dictionary<bool, int> biMap;

		public List<TestPOD> podList;

		public Dictionary<int, TestPOD> ipodMap;

		public Dictionary<TestPOD, int> podiMap;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			testEnum = (TestEnum)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			b0 = (sbyte)(inputStream.HasRemaining() ? inputStream.Read_byte() : 0);
			a0 = (inputStream.HasRemaining() ? inputStream.Read_bytes() : null);
			a00 = (inputStream.HasRemaining() ? inputStream.Read_list_bytes() : null);
			a000 = (inputStream.HasRemaining() ? inputStream.Read_map_int_bytes() : null);
			a1 = (inputStream.HasRemaining() ? inputStream.Read_uint() : 0u);
			a2 = (byte)(inputStream.HasRemaining() ? inputStream.Read_ubyte() : 0);
			a3 = (ushort)(inputStream.HasRemaining() ? inputStream.Read_ushort() : 0);
			s = (inputStream.HasRemaining() ? inputStream.Read_string() : null);
			ix = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			f = (inputStream.HasRemaining() ? inputStream.Read_float() : 0f);
			d = (inputStream.HasRemaining() ? inputStream.Read_double() : 0.0);
			l = (inputStream.HasRemaining() ? inputStream.Read_long() : 0);
			bx = inputStream.HasRemaining() && inputStream.Read_boolean();
			pod = (inputStream.HasRemaining() ? inputStream.Read_pod(TestPOD.DynamicFactory) : null);
			sList = (inputStream.HasRemaining() ? inputStream.Read_list_string() : null);
			iList = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
			fList = (inputStream.HasRemaining() ? inputStream.Read_list_float() : null);
			dList = (inputStream.HasRemaining() ? inputStream.Read_list_double() : null);
			lList = (inputStream.HasRemaining() ? inputStream.Read_list_long() : null);
			bList = (inputStream.HasRemaining() ? inputStream.Read_list_boolean() : null);
			isMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_string() : null);
			iiMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_int() : null);
			ifMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_float() : null);
			idMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_double() : null);
			ilMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_long() : null);
			ibMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_boolean() : null);
			siMap = (inputStream.HasRemaining() ? inputStream.Read_map_string_int() : null);
			fiMap = (inputStream.HasRemaining() ? inputStream.Read_map_float_int() : null);
			diMap = (inputStream.HasRemaining() ? inputStream.Read_map_double_int() : null);
			liMap = (inputStream.HasRemaining() ? inputStream.Read_map_long_int() : null);
			biMap = (inputStream.HasRemaining() ? inputStream.Read_map_boolean_int() : null);
			podList = (inputStream.HasRemaining() ? inputStream.Read_list_pod(TestPOD.DynamicFactory) : null);
			ipodMap = (inputStream.HasRemaining() ? inputStream.Read_map_int_pod(TestPOD.DynamicFactory) : null);
			podiMap = (inputStream.HasRemaining() ? inputStream.Read_map_pod_int(TestPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 1001007;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.testResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", testEnum=");
			stringBuilder.Append(testEnum);
			stringBuilder.Append(", b0=");
			stringBuilder.Append(b0);
			stringBuilder.Append(", a0=");
			stringBuilder.Append(a0);
			stringBuilder.Append(", a00=");
			stringBuilder.Append(ListExtensions.ToString(a00));
			stringBuilder.Append(", a000=");
			stringBuilder.Append(DictionaryExtensions.ToString(a000));
			stringBuilder.Append(", a1=");
			stringBuilder.Append(a1);
			stringBuilder.Append(", a2=");
			stringBuilder.Append(a2);
			stringBuilder.Append(", a3=");
			stringBuilder.Append(a3);
			stringBuilder.Append(", s=");
			stringBuilder.Append(s);
			stringBuilder.Append(", ix=");
			stringBuilder.Append(ix);
			stringBuilder.Append(", f=");
			stringBuilder.Append(f);
			stringBuilder.Append(", d=");
			stringBuilder.Append(d);
			stringBuilder.Append(", l=");
			stringBuilder.Append(l);
			stringBuilder.Append(", bx=");
			stringBuilder.Append(bx);
			stringBuilder.Append(", pod=");
			stringBuilder.Append(pod);
			stringBuilder.Append(", sList=");
			stringBuilder.Append(ListExtensions.ToString(sList));
			stringBuilder.Append(", iList=");
			stringBuilder.Append(ListExtensions.ToString(iList));
			stringBuilder.Append(", fList=");
			stringBuilder.Append(ListExtensions.ToString(fList));
			stringBuilder.Append(", dList=");
			stringBuilder.Append(ListExtensions.ToString(dList));
			stringBuilder.Append(", lList=");
			stringBuilder.Append(ListExtensions.ToString(lList));
			stringBuilder.Append(", bList=");
			stringBuilder.Append(ListExtensions.ToString(bList));
			stringBuilder.Append(", isMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(isMap));
			stringBuilder.Append(", iiMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(iiMap));
			stringBuilder.Append(", ifMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(ifMap));
			stringBuilder.Append(", idMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(idMap));
			stringBuilder.Append(", ilMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(ilMap));
			stringBuilder.Append(", ibMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(ibMap));
			stringBuilder.Append(", siMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(siMap));
			stringBuilder.Append(", fiMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(fiMap));
			stringBuilder.Append(", diMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(diMap));
			stringBuilder.Append(", liMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(liMap));
			stringBuilder.Append(", biMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(biMap));
			stringBuilder.Append(", podList=");
			stringBuilder.Append(ListExtensions.ToString(podList));
			stringBuilder.Append(", ipodMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(ipodMap));
			stringBuilder.Append(", podiMap=");
			stringBuilder.Append(DictionaryExtensions.ToString(podiMap));
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction testCountResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<TestCountResultData> messageWrapper = (MessageWrapper<TestCountResultData>)wrapper;
			SC_testCountResult(session, ref messageWrapper.message);
			MessageWrapperPool<TestCountResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyCount_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyCountData> messageWrapper = (MessageWrapper<NotifyCountData>)wrapper;
			SC_notifyCount(session, messageWrapper.message.count);
			MessageWrapperPool<NotifyCountData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction testResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<TestResultData> messageWrapper = (MessageWrapper<TestResultData>)wrapper;
			SC_testResult(session, ref messageWrapper.message);
			MessageWrapperPool<TestResultData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				1001004,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<TestCountResultData> messageWrapper = MessageWrapperPool<TestCountResultData>.Get();
					messageWrapper.Init(session, testCountResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1001005,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyCountData> messageWrapper = MessageWrapperPool<NotifyCountData>.Get();
					messageWrapper.Init(session, notifyCount_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				1001007,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<TestResultData> messageWrapper = MessageWrapperPool<TestResultData>.Get();
					messageWrapper.Init(session, testResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_testCountResult(ISession session, ref TestCountResultData message)
	{
		_SC_testCountResult(session, ref message);
	}

	void _SC_testCountResult(ISession session, ref TestCountResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1001004, message.code);
		Singleton<MsgAsyncAwaiter<TestCountResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyCount(ISession session, int count);

	void SC_testResult(ISession session, ref TestResultData message)
	{
		_SC_testResult(session, ref message);
	}

	void _SC_testResult(ISession session, ref TestResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(1001007, message.code);
		Singleton<MsgAsyncAwaiter<TestResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	UniTask<TestCountResultData> CS_testCount(int count)
	{
		return _CS_testCount(count);
	}

	UniTask<TestCountResultData> _CS_testCount(int count)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<TestCountResultData>(default);
		}
		UniTask<TestCountResultData> result = Singleton<MsgAsyncAwaiter<TestCountResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_testCount(count));
			NetProtocolHelper.beginCallRequest?.Invoke(1001004);
		}
		return result;
	}

	static SendPackage Pack_for_testCount(int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1001002;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(count);
		return sendPackage;
	}

	bool CS_uploadCount(int count)
	{
		return _CS_uploadCount(count);
	}

	bool _CS_uploadCount(int count)
	{
		return GetSession()?.SendPack(Pack_for_uploadCount(count)) ?? false;
	}

	static SendPackage Pack_for_uploadCount(int count)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1001003;
		sendPackage.StartWrite();
		sendPackage.OutputStream.Write_int(count);
		return sendPackage;
	}

	UniTask<TestResultData> CS_test(TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap)
	{
		return _CS_test(testEnum, b0, a0, a00, a000, a1, a2, a3, s, ix, f, d, l, bx, pod, sList, iList, fList, dList, lList, bList, isMap, iiMap, ifMap, idMap, ilMap, ibMap, siMap, fiMap, diMap, liMap, biMap, podList, ipodMap, podiMap);
	}

	UniTask<TestResultData> _CS_test(TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<TestResultData>(default);
		}
		UniTask<TestResultData> result = Singleton<MsgAsyncAwaiter<TestResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_test(testEnum, b0, a0, a00, a000, a1, a2, a3, s, ix, f, d, l, bx, pod, sList, iList, fList, dList, lList, bList, isMap, iiMap, ifMap, idMap, ilMap, ibMap, siMap, fiMap, diMap, liMap, biMap, podList, ipodMap, podiMap));
			NetProtocolHelper.beginCallRequest?.Invoke(1001007);
		}
		return result;
	}

	static SendPackage Pack_for_test(TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 1001006;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_byte((sbyte)testEnum);
		outputStream.Write_byte(b0);
		outputStream.Write_bytes(a0);
		outputStream.Write_list_bytes(a00);
		outputStream.Write_map_int_bytes(a000);
		outputStream.Write_uint(a1);
		outputStream.Write_ubyte(a2);
		outputStream.Write_ushort(a3);
		outputStream.Write_string(s);
		outputStream.Write_int(ix);
		outputStream.Write_float(f);
		outputStream.Write_double(d);
		outputStream.Write_long(l);
		outputStream.Write_boolean(bx);
		outputStream.Write_pod(pod);
		outputStream.Write_list_string(sList);
		outputStream.Write_list_int(iList);
		outputStream.Write_list_float(fList);
		outputStream.Write_list_double(dList);
		outputStream.Write_list_long(lList);
		outputStream.Write_list_boolean(bList);
		outputStream.Write_map_int_string(isMap);
		outputStream.Write_map_int_int(iiMap);
		outputStream.Write_map_int_float(ifMap);
		outputStream.Write_map_int_double(idMap);
		outputStream.Write_map_int_long(ilMap);
		outputStream.Write_map_int_boolean(ibMap);
		outputStream.Write_map_string_int(siMap);
		outputStream.Write_map_float_int(fiMap);
		outputStream.Write_map_double_int(diMap);
		outputStream.Write_map_long_int(liMap);
		outputStream.Write_map_boolean_int(biMap);
		outputStream.Write_list_pod(podList);
		outputStream.Write_map_int_pod(ipodMap);
		outputStream.Write_map_pod_int(podiMap);
		return sendPackage;
	}
}
