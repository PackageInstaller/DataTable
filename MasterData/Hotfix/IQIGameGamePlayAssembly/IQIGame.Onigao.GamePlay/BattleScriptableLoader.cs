using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class BattleScriptableLoader
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNoiseConfig_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NoiseSettings> _003C_003Et__builder;

		public string path;

		private UniTask<NoiseSettings>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			NoiseSettings result;
			try
			{
				UniTask<NoiseSettings>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = _resLoader.LoadABAssetAwait<NoiseSettings>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetConfig_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BattleAnimationMoveConfig> _003C_003Et__builder;

		public string name;

		private UniTask<BattleAnimationMoveConfig>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleAnimationMoveConfig result;
			try
			{
				UniTask<BattleAnimationMoveConfig>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (!_animationMoveConfigs.TryGetValue(name, out var value))
				{
					string battleAnimationMoveCurvePath = PathConstant.GetBattleAnimationMoveCurvePath(name);
					awaiter = _curveLoader.LoadABAssetAwait<BattleAnimationMoveConfig>(battleAnimationMoveCurvePath).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_008e;
				}
				result = value;
				goto end_IL_0007;
				IL_008e:
				value = awaiter.GetResult();
				if (_curveLoader == null)
				{
					result = null;
				}
				else
				{
					_animationMoveConfigs.set_Item(name, value);
					result = value;
				}
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static EffectReuseConfig _reuseConfig;

	private static EffectPreloadConfig _preloadConfig;

	private static BattleBulletConfig _bulletConfig;

	private static Dictionary<string, BattleAnimationMoveConfig> _animationMoveConfigs = new Dictionary<string, BattleAnimationMoveConfig>();

	private static ResLoader _resLoader;

	private static ResLoader _curveLoader;

	public static int BulletCount => _bulletConfig.bulletConfig?.Length ?? 0;

	public static async UniTask Initialize()
	{
		if (_curveLoader != null)
		{
			Dispose();
		}
		if (_reuseConfig == null)
		{
			if (_resLoader == null)
			{
				_resLoader = ResLoader.Create();
			}
			TextAsset textAsset = await _resLoader.LoadABAssetAwait<TextAsset>(PathConstant.GetCharacterEffectReuseConfigPath());
			if (textAsset != null)
			{
				_reuseConfig = new EffectReuseConfig();
				_reuseConfig.DeSerialize(new ByteBuf(textAsset.bytes));
			}
			if (_reuseConfig.roles.Count == 0)
			{
				LogGame.LogError("EffectReuseConfig 未配置任何复用配置");
			}
		}
		if (_preloadConfig == null)
		{
			_preloadConfig = await _resLoader.LoadABAssetAwait<EffectPreloadConfig>(PathConstant.GetCharacterEffectPreloadConfigPath());
		}
		if (_bulletConfig == null)
		{
			_bulletConfig = await _resLoader.LoadABAssetAwait<BattleBulletConfig>(PathConstant.GetBulletConfigPath());
		}
	}

	public static void Dispose()
	{
		if (_curveLoader != null)
		{
			ResLoader curveLoader = _curveLoader;
			_curveLoader = null;
			curveLoader.Put2Pool();
		}
		_animationMoveConfigs.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadNoiseConfig_003Ed__8))]
	public static UniTask<NoiseSettings> LoadNoiseConfig(string path)
	{
		_003CLoadNoiseConfig_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<NoiseSettings>.Create();
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static string GetHeroEffectPath(string roleName, string effectName)
	{
		string value = roleName;
		if (_reuseConfig != null && _reuseConfig.roles.TryGetValue(value, out var value2) && !value2.effects.TryGetValue(effectName, out value))
		{
			value = roleName;
		}
		return PathConstant.GetHeroEffectPath(value, effectName);
	}

	public static string GetMonsterEffectPath(string roleName, string effectName)
	{
		string value = roleName;
		if (_reuseConfig != null && _reuseConfig.roles.TryGetValue(roleName, out var value2) && !value2.effects.TryGetValue(effectName, out value))
		{
			value = roleName;
			LogGame.LogError("找到了怪物" + roleName + "的复用配置单未找到特效" + effectName + ",请检查特效配置 \n" + GetReuseConfigStr(roleName));
		}
		return PathConstant.GetMonsterEffectPath(value, effectName);
	}

	public static List<string> GetEffects(string roleName)
	{
		if (_preloadConfig != null && _preloadConfig.effects.TryGetValue(roleName, out var value))
		{
			return value;
		}
		return null;
	}

	public static string GetReuseConfigStr(string rRoleName = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_reuseConfig != null)
		{
			EffectRoleReuseConfig value;
			if (string.IsNullOrEmpty(rRoleName))
			{
				stringBuilder.AppendLine("复用特效全量配置:");
				foreach (KeyValuePair<string, EffectRoleReuseConfig> role in _reuseConfig.roles)
				{
					stringBuilder.AppendLine(role.Key + "已配置的特效如下:");
					foreach (KeyValuePair<string, string> effect in role.Value.effects)
					{
						stringBuilder.AppendLine("    " + effect.Key + " -> " + effect.Value);
					}
				}
			}
			else if (_reuseConfig.roles.TryGetValue(rRoleName, out value))
			{
				stringBuilder.AppendLine(rRoleName + "已配置的特效如下:");
				foreach (KeyValuePair<string, string> effect2 in value.effects)
				{
					stringBuilder.AppendLine("    " + effect2.Key + " -> " + effect2.Value);
				}
			}
		}
		else
		{
			stringBuilder.Append("_reuseConfig为空，已卸载");
		}
		return stringBuilder.ToString();
	}

	public static BulletConfig GetBulletConfig(int index)
	{
		BulletConfig[] bulletConfig = _bulletConfig.bulletConfig;
		if (bulletConfig == null)
		{
			return null;
		}
		return bulletConfig[index];
	}

	[AsyncStateMachine(typeof(_003CGetConfig_003Ed__16))]
	public static UniTask<BattleAnimationMoveConfig> GetConfig(string name)
	{
		_003CGetConfig_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<BattleAnimationMoveConfig>.Create();
		stateMachine.name = name;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
