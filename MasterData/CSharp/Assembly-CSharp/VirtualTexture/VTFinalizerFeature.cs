using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

[DisallowMultipleRendererFeature(null)]
public class VTFinalizerFeature : ScriptableRendererFeature
{
	private static VTFinalizerFeature s_instance;

	private VTFinalizerPass _pass;

	private List<CommandBuffer> _pendingCommands;

	private HashSet<RVTFinalizer> _registeredFinalizers;

	public static VTFinalizerFeature Instance => s_instance;

	public static bool IsInitialized => s_instance != null;

	public override void Create()
	{
		s_instance = this;
		_pendingCommands = new List<CommandBuffer>();
		_registeredFinalizers = new HashSet<RVTFinalizer>();
		_pass = new VTFinalizerPass(_pendingCommands);
	}

	public static bool TryAddToRenderer(ScriptableRenderer renderer)
	{
		if (s_instance != null)
		{
			return true;
		}
		if (renderer == null)
		{
			return false;
		}
		VTFinalizerFeature feature = ScriptableObject.CreateInstance<VTFinalizerFeature>();
		renderer.AddFeature(feature);
		return s_instance != null;
	}

	public void RegisterFinalizer(RVTFinalizer finalizer)
	{
		if (finalizer != null)
		{
			_registeredFinalizers.Add(finalizer);
		}
	}

	public void UnregisterFinalizer(RVTFinalizer finalizer)
	{
		if (finalizer != null)
		{
			_registeredFinalizers.Remove(finalizer);
		}
	}

	public void AddPendingCommand(CommandBuffer cmd)
	{
		if (cmd != null)
		{
			_pendingCommands.Add(cmd);
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (_pendingCommands.Count != 0)
		{
			renderer.EnqueuePass(_pass);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (_pendingCommands != null)
			{
				foreach (CommandBuffer pendingCommand in _pendingCommands)
				{
					if (pendingCommand != null)
					{
						pendingCommand.Clear();
						CommandBufferPool.Release(pendingCommand);
					}
				}
				_pendingCommands.Clear();
				_pendingCommands = null;
			}
			if (_pass != null)
			{
				_pass.Dispose();
				_pass = null;
			}
			_registeredFinalizers?.Clear();
			_registeredFinalizers = null;
			s_instance = null;
		}
		base.Dispose(disposing);
	}
}
