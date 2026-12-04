using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetLogicServerTest : INetServerModule
{
	public class TestCountResult : MessageResult
	{
		private int count;

		public TestCountResult(Task<TestCountResult> future)
			: base(future)
		{
		}

		public TestCountResult(int code)
			: base(code)
		{
		}

		public new TestCountResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal TestCountResult(int code, int count)
		{
			base.code = code;
			this.count = count;
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<TestCountResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1001004;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1001004;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_int(count);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.SC_testCountResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyCount : MessageNotify
	{
		private int count;

		public NotifyCount(int count)
		{
			this.count = count;
		}

		public override int GetMessageId()
		{
			return 1001005;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1001005;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_int(count);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.SC_notifyCount { ");
			stringBuilder.Append("count=");
			stringBuilder.Append(count);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class TestResult : MessageResult
	{
		private TestEnum testEnum;

		private sbyte b0;

		private byte[] a0;

		private List<byte[]> a00;

		private Dictionary<int, byte[]> a000;

		private uint a1;

		private byte a2;

		private ushort a3;

		private string s;

		private int ix;

		private float f;

		private double d;

		private long l;

		private bool bx;

		private TestPOD pod;

		private List<string> sList;

		private List<int> iList;

		private List<float> fList;

		private List<double> dList;

		private List<long> lList;

		private List<bool> bList;

		private Dictionary<int, string> isMap;

		private Dictionary<int, int> iiMap;

		private Dictionary<int, float> ifMap;

		private Dictionary<int, double> idMap;

		private Dictionary<int, long> ilMap;

		private Dictionary<int, bool> ibMap;

		private Dictionary<string, int> siMap;

		private Dictionary<float, int> fiMap;

		private Dictionary<double, int> diMap;

		private Dictionary<long, int> liMap;

		private Dictionary<bool, int> biMap;

		private List<TestPOD> podList;

		private Dictionary<int, TestPOD> ipodMap;

		private Dictionary<TestPOD, int> podiMap;

		public TestResult(Task<TestResult> future)
			: base(future)
		{
		}

		public TestResult(int code)
			: base(code)
		{
		}

		public new TestResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal TestResult(int code, TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap)
		{
			base.code = code;
			this.testEnum = testEnum;
			this.b0 = b0;
			this.a0 = a0;
			this.a00 = ((a00 == null) ? null : new List<byte[]>(a00));
			this.a000 = ((a000 == null) ? null : new Dictionary<int, byte[]>(a000));
			this.a1 = a1;
			this.a2 = a2;
			this.a3 = a3;
			this.s = s;
			this.ix = ix;
			this.f = f;
			this.d = d;
			this.l = l;
			this.bx = bx;
			this.pod = pod;
			this.sList = ((sList == null) ? null : new List<string>(sList));
			this.iList = ((iList == null) ? null : new List<int>(iList));
			this.fList = ((fList == null) ? null : new List<float>(fList));
			this.dList = ((dList == null) ? null : new List<double>(dList));
			this.lList = ((lList == null) ? null : new List<long>(lList));
			this.bList = ((bList == null) ? null : new List<bool>(bList));
			this.isMap = ((isMap == null) ? null : new Dictionary<int, string>(isMap));
			this.iiMap = ((iiMap == null) ? null : new Dictionary<int, int>(iiMap));
			this.ifMap = ((ifMap == null) ? null : new Dictionary<int, float>(ifMap));
			this.idMap = ((idMap == null) ? null : new Dictionary<int, double>(idMap));
			this.ilMap = ((ilMap == null) ? null : new Dictionary<int, long>(ilMap));
			this.ibMap = ((ibMap == null) ? null : new Dictionary<int, bool>(ibMap));
			this.siMap = ((siMap == null) ? null : new Dictionary<string, int>(siMap));
			this.fiMap = ((fiMap == null) ? null : new Dictionary<float, int>(fiMap));
			this.diMap = ((diMap == null) ? null : new Dictionary<double, int>(diMap));
			this.liMap = ((liMap == null) ? null : new Dictionary<long, int>(liMap));
			this.biMap = ((biMap == null) ? null : new Dictionary<bool, int>(biMap));
			this.podList = ((podList == null) ? null : new List<TestPOD>(podList));
			this.ipodMap = ((ipodMap == null) ? null : new Dictionary<int, TestPOD>(ipodMap));
			this.podiMap = ((podiMap == null) ? null : new Dictionary<TestPOD, int>(podiMap));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<TestResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 1001007;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 1001007;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.SC_testResult { ");
			stringBuilder.Append("code=");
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
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class TestCountRequest : IReceiveMessage, IMessage
	{
		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1001002;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.testCount");
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class UploadCountRequest : IReceiveMessage, IMessage
	{
		internal int count;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			count = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
		}

		public int GetMessageId()
		{
			return 1001003;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.uploadCount");
			stringBuilder.Append(", count=");
			stringBuilder.Append(count);
			return stringBuilder.ToString();
		}
	}

	private class TestRequest : IReceiveMessage, IMessage
	{
		internal TestEnum testEnum;

		internal sbyte b0;

		internal byte[] a0;

		internal List<byte[]> a00;

		internal Dictionary<int, byte[]> a000;

		internal uint a1;

		internal byte a2;

		internal ushort a3;

		internal string s;

		internal int ix;

		internal float f;

		internal double d;

		internal long l;

		internal bool bx;

		internal TestPOD pod;

		internal List<string> sList;

		internal List<int> iList;

		internal List<float> fList;

		internal List<double> dList;

		internal List<long> lList;

		internal List<bool> bList;

		internal Dictionary<int, string> isMap;

		internal Dictionary<int, int> iiMap;

		internal Dictionary<int, float> ifMap;

		internal Dictionary<int, double> idMap;

		internal Dictionary<int, long> ilMap;

		internal Dictionary<int, bool> ibMap;

		internal Dictionary<string, int> siMap;

		internal Dictionary<float, int> fiMap;

		internal Dictionary<double, int> diMap;

		internal Dictionary<long, int> liMap;

		internal Dictionary<bool, int> biMap;

		internal List<TestPOD> podList;

		internal Dictionary<int, TestPOD> ipodMap;

		internal Dictionary<TestPOD, int> podiMap;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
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
			return 1001006;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LogicServerTest.test");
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

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler>
		{
			{
				1001002,
				(ISession session, IReceiveMessage data) =>
				{
					TestCountRequest testCountRequest = (TestCountRequest)data;
					return CS_testCount(session, testCountRequest.count);
				}
			},
			{
				1001003,
				(ISession session, IReceiveMessage data) =>
				{
					UploadCountRequest uploadCountRequest = (UploadCountRequest)data;
					CS_uploadCount(session, uploadCountRequest.count);
					return VoidMessageResult.Instance;
				}
			},
			{
				1001006,
				(ISession session, IReceiveMessage data) =>
				{
					TestRequest testRequest = (TestRequest)data;
					return CS_test(session, testRequest.testEnum, testRequest.b0, testRequest.a0, testRequest.a00, testRequest.a000, testRequest.a1, testRequest.a2, testRequest.a3, testRequest.s, testRequest.ix, testRequest.f, testRequest.d, testRequest.l, testRequest.bx, testRequest.pod, testRequest.sList, testRequest.iList, testRequest.fList, testRequest.dList, testRequest.lList, testRequest.bList, testRequest.isMap, testRequest.iiMap, testRequest.ifMap, testRequest.idMap, testRequest.ilMap, testRequest.ibMap, testRequest.siMap, testRequest.fiMap, testRequest.diMap, testRequest.liMap, testRequest.biMap, testRequest.podList, testRequest.ipodMap, testRequest.podiMap);
				}
			}
		};
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>>
		{
			{
				1001002,
				() => new TestCountRequest()
			},
			{
				1001003,
				() => new UploadCountRequest()
			},
			{
				1001006,
				() => new TestRequest()
			}
		};
	}

	protected TestCountResult CS_testCount(ISession session, int count);

	protected bool CS_uploadCount(ISession session, int count);

	protected TestResult CS_test(ISession session, TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap);

	TestCountResult SC_testCountResult(Task<TestCountResult> future)
	{
		return new TestCountResult(future);
	}

	TestCountResult SC_testCountResult(int code, int count)
	{
		return new TestCountResult(code, count);
	}

	TestCountResult SC_testCountResult(int code)
	{
		return new TestCountResult(code);
	}

	bool SC_notifyCount(ISession session, int count)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyCount(count));
	}

	void SC_notifyCount_Broadcast(List<ISession> sessions, int count)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyCount(count));
	}

	TestResult SC_testResult(Task<TestResult> future)
	{
		return new TestResult(future);
	}

	TestResult SC_testResult(int code, TestEnum testEnum, sbyte b0, byte[] a0, List<byte[]> a00, Dictionary<int, byte[]> a000, uint a1, byte a2, ushort a3, string s, int ix, float f, double d, long l, bool bx, TestPOD pod, List<string> sList, List<int> iList, List<float> fList, List<double> dList, List<long> lList, List<bool> bList, Dictionary<int, string> isMap, Dictionary<int, int> iiMap, Dictionary<int, float> ifMap, Dictionary<int, double> idMap, Dictionary<int, long> ilMap, Dictionary<int, bool> ibMap, Dictionary<string, int> siMap, Dictionary<float, int> fiMap, Dictionary<double, int> diMap, Dictionary<long, int> liMap, Dictionary<bool, int> biMap, List<TestPOD> podList, Dictionary<int, TestPOD> ipodMap, Dictionary<TestPOD, int> podiMap)
	{
		return new TestResult(code, testEnum, b0, a0, a00, a000, a1, a2, a3, s, ix, f, d, l, bx, pod, sList, iList, fList, dList, lList, bList, isMap, iiMap, ifMap, idMap, ilMap, ibMap, siMap, fiMap, diMap, liMap, biMap, podList, ipodMap, podiMap);
	}

	TestResult SC_testResult(int code)
	{
		return new TestResult(code);
	}
}
