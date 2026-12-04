using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class StoryFactoryClient
{
	public static StoryActionData CreateActionData(this EStoryAction type)
	{
		return type switch
		{
			EStoryAction.Move => new StoryActionData_Move(), 
			EStoryAction.Fade => new StoryActionData_Fade(), 
			EStoryAction.Shake => new StoryActionData_Shake(), 
			EStoryAction.Scale => new StoryActionData_Scale(), 
			EStoryAction.Animation => new StoryActionData_Animation(), 
			EStoryAction.Queue => new StoryActionData_Queue(), 
			EStoryAction.Parallel => new StoryActionData_Parallel(), 
			EStoryAction.L2DAnimation => new StoryActionData_L2DAnimation(), 
			EStoryAction.Flip => new StoryActionData_Flip(), 
			EStoryAction.L2DHidePart => new StoryActionData_L2DHidePart(), 
			EStoryAction.L2DExpression => new StoryActionData_L2DExpression(), 
			EStoryAction.L2DEffect => new StoryActionData_L2DEffect(), 
			EStoryAction.MoveFree => new StoryActionData_MoveFree(), 
			EStoryAction.Effect => new StoryActionData_Effect(), 
			EStoryAction.Rotate => new StoryActionData_Rotate(), 
			EStoryAction.RotateAnim => new StoryActionData_RotateAnim(), 
			EStoryAction.ScaleAnim => new StoryActionData_ScaleAnim(), 
			EStoryAction.ScaleXYAnim => new StoryActionData_ScaleXYAnim(), 
			_ => new StoryActionData(), 
		};
	}

	public static StoryAction GetAction(UIStory ui, GameObject root, StoryActionConfig config)
	{
		StoryAction storyAction = null;
		StoryActionData data = config.data;
		if (!(data is StoryActionData_Move))
		{
			if (!(data is StoryActionData_Fade))
			{
				if (!(data is StoryActionData_Shake))
				{
					if (!(data is StoryActionData_Scale))
					{
						if (!(data is StoryActionData_Animation))
						{
							if (!(data is StoryActionData_Queue))
							{
								if (!(data is StoryActionData_Parallel))
								{
									if (!(data is StoryActionData_L2DAnimation))
									{
										if (!(data is StoryActionData_Flip))
										{
											if (!(data is StoryActionData_L2DHidePart))
											{
												if (!(data is StoryActionData_L2DExpression))
												{
													if (!(data is StoryActionData_L2DEffect))
													{
														if (!(data is StoryActionData_MoveFree))
														{
															if (!(data is StoryActionData_Effect))
															{
																if (!(data is StoryActionData_Rotate))
																{
																	if (!(data is StoryActionData_RotateAnim))
																	{
																		if (!(data is StoryActionData_ScaleAnim))
																		{
																			if (data is StoryActionData_ScaleXYAnim)
																			{
																				storyAction = ClassPool<StoryAction_ScaleXYAnim>.Get();
																			}
																		}
																		else
																		{
																			storyAction = ClassPool<StoryAction_ScaleAnim>.Get();
																		}
																	}
																	else
																	{
																		storyAction = ClassPool<StoryAction_RotateAnim>.Get();
																	}
																}
																else
																{
																	storyAction = ClassPool<StoryAction_Rotate>.Get();
																}
															}
															else
															{
																storyAction = ClassPool<StoryAction_Effect>.Get();
															}
														}
														else
														{
															storyAction = ClassPool<StoryAction_MoveFree>.Get();
														}
													}
													else
													{
														storyAction = ClassPool<StoryAction_L2DEffect>.Get();
													}
												}
												else
												{
													storyAction = ClassPool<StoryAction_L2DExpression>.Get();
												}
											}
											else
											{
												storyAction = ClassPool<StoryAction_L2DHidePart>.Get();
											}
										}
										else
										{
											storyAction = ClassPool<StoryAction_Flip>.Get();
										}
									}
									else
									{
										storyAction = ClassPool<StoryAction_L2DAnimation>.Get();
									}
								}
								else
								{
									storyAction = ClassPool<StoryAction_Parallel>.Get();
								}
							}
							else
							{
								storyAction = ClassPool<StoryAction_Queue>.Get();
							}
						}
						else
						{
							storyAction = ClassPool<StoryAction_Animation>.Get();
						}
					}
					else
					{
						storyAction = ClassPool<StoryAction_Scale>.Get();
					}
				}
				else
				{
					storyAction = ClassPool<StoryAction_Shake>.Get();
				}
			}
			else
			{
				storyAction = ClassPool<StoryAction_Fade>.Get();
			}
		}
		else
		{
			storyAction = ClassPool<StoryAction_Move>.Get();
		}
		if (storyAction != null && root != null)
		{
			storyAction.id = config.id;
			if (storyAction.Initialize(ui, root, config.data))
			{
				return storyAction;
			}
			storyAction.Free();
		}
		return null;
	}
}
