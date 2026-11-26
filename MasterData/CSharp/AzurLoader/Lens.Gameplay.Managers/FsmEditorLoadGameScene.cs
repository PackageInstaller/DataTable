using System;
using System.Linq;
using System.Reflection;
using Azur;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Managers;

public class FsmEditorLoadGameScene : IStateNode
{
	private StateMachine _machine;

	void IStateNode.OnCreate(StateMachine machine)
	{
		_machine = machine;
	}

	void IStateNode.OnEnter()
	{
		Run().Forget();
	}

	void IStateNode.OnUpdate()
	{
	}

	void IStateNode.OnExit()
	{
	}

	private async UniTaskVoid Run()
	{
	}

	private void GameStartUp()
	{
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == AssemblyHotfixUtil.Assembly.AzurGame);
		if (assembly != null)
		{
			assembly.GetType("Lens.GameStartNew").GetMethod("Startup").Invoke(null, null);
		}
		else
		{
			MJLog.LogError("AzurLoader Load Assembly null");
		}
	}
}
