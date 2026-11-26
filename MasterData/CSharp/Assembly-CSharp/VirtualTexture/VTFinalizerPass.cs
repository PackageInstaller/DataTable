using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

public class VTFinalizerPass : ScriptableRenderPass
{
	private List<CommandBuffer> _commands;

	private const string _profilerName = "[VT]FinalizerPass";

	public VTFinalizerPass(List<CommandBuffer> sharedCommands)
	{
		_commands = sharedCommands;
		renderPassEvent = RenderPassEvent.BeforeRenderingShadows;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (_commands == null || _commands.Count == 0)
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("[VT]FinalizerPass");
		commandBuffer.BeginSample("[VT]FinalizerPass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		foreach (CommandBuffer command in _commands)
		{
			context.ExecuteCommandBuffer(command);
			command.Clear();
			CommandBufferPool.Release(command);
		}
		commandBuffer.EndSample("[VT]FinalizerPass");
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		_commands.Clear();
	}

	public void Dispose()
	{
		if (_commands == null)
		{
			return;
		}
		foreach (CommandBuffer command in _commands)
		{
			if (command != null)
			{
				command.Clear();
				CommandBufferPool.Release(command);
			}
		}
		_commands.Clear();
		_commands = null;
	}
}
