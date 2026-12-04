using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;
using Newtonsoft.Json.Utilities;
using UnityEngine.Scripting;

namespace IQIGame.Onigao.GameAOT;

public class RefTypes
{
	[Preserve]
	internal static readonly Type[] KeepAliveTypes = new Type[1] { typeof(RuntimeBinderException) };

	public void MyAOTRefs()
	{
		new HashSet<string>();
		new Dictionary<Type, object>();
		new Dictionary<string, object>();
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = default;
		IAsyncStateMachine stateMachine = null;
		asyncVoidMethodBuilder.Start(ref stateMachine);
		new List<object>();
		new HashSet<object>();
		new Dictionary<object, object>();
		new List<int>();
		new HashSet<int>();
		new Dictionary<int, int>();
		new Dictionary<string, int>();
		new List<bool>();
		new Dictionary<int, bool>();
		new Dictionary<string, bool>();
		new List<float>();
		new Dictionary<int, float>();
		new Dictionary<string, float>();
		new List<double>();
		new Dictionary<int, double>();
		new Dictionary<string, double>();
		AotHelper.EnsureList<int>();
		AotHelper.EnsureList<string>();
	}
}
