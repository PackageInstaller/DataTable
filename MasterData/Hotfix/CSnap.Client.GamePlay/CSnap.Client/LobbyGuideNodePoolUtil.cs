using CSnap.Core;

namespace CSnap.Client;

public static class LobbyGuideNodePoolUtil
{
	public static LobbyGuideNodeBase GetNode(string name)
	{
		return name switch
		{
			"A_CloseDialog" => (LobbyGuideNodeBase)GenericPool<LobbyGuide_CloseDialog>.Get(), 
			"C_UIClose" => GenericPool<LobbyGuide_UIClose>.Get(), 
			"C_UISilentClick" => GenericPool<LobbyGuide_UISilentClick>.Get(), 
			"C_UIClickAllowMulti" => GenericPool<LobbyGuide_UIClickAllowMulti>.Get(), 
			"C_Mask" => GenericPool<LobbyGuide_Mask>.Get(), 
			"C_UIOpen" => GenericPool<LobbyGuide_UIOpen>.Get(), 
			"C_WaitForUpdateTask" => GenericPool<LobbyGuide_WaitForUpdateTask>.Get(), 
			"Split" => GenericPool<LobbyGuide_Split>.Get(), 
			"C_CheckUIOpen" => GenericPool<LobbyGuide_CheckUIOpen>.Get(), 
			"Merge" => GenericPool<LobbyGuide_Merge>.Get(), 
			"C_CheckCondition" => GenericPool<LobbyGuide_CheckCondition>.Get(), 
			"C_OpenDialog" => GenericPool<LobbyGuide_OpenDialog>.Get(), 
			"C_KeyNodeRecord" => GenericPool<LobbyGuide_KeyNodeRecord>.Get(), 
			"C_UIClick" => GenericPool<LobbyGuide_UIClick>.Get(), 
			"C_ClickMask" => GenericPool<LobbyGuide_ClickMask>.Get(), 
			"C_ItemDrop" => GenericPool<LobbyGuide_ItemDrop>.Get(), 
			_ => null, 
		};
	}

	public static void ReleaseNode(LobbyGuideNodeBase node)
	{
		if (!(node is LobbyGuide_CloseDialog toRelease))
		{
			if (!(node is LobbyGuide_UIClose toRelease2))
			{
				if (!(node is LobbyGuide_UISilentClick toRelease3))
				{
					if (!(node is LobbyGuide_UIClickAllowMulti toRelease4))
					{
						if (!(node is LobbyGuide_Mask toRelease5))
						{
							if (!(node is LobbyGuide_UIOpen toRelease6))
							{
								if (!(node is LobbyGuide_WaitForUpdateTask toRelease7))
								{
									if (!(node is LobbyGuide_Split toRelease8))
									{
										if (!(node is LobbyGuide_CheckUIOpen toRelease9))
										{
											if (!(node is LobbyGuide_Merge toRelease10))
											{
												if (!(node is LobbyGuide_CheckCondition toRelease11))
												{
													if (!(node is LobbyGuide_OpenDialog toRelease12))
													{
														if (!(node is LobbyGuide_KeyNodeRecord toRelease13))
														{
															if (!(node is LobbyGuide_UIClick toRelease14))
															{
																if (!(node is LobbyGuide_ClickMask toRelease15))
																{
																	if (node is LobbyGuide_ItemDrop toRelease16)
																	{
																		GenericPool<LobbyGuide_ItemDrop>.Release(toRelease16);
																	}
																}
																else
																{
																	GenericPool<LobbyGuide_ClickMask>.Release(toRelease15);
																}
															}
															else
															{
																GenericPool<LobbyGuide_UIClick>.Release(toRelease14);
															}
														}
														else
														{
															GenericPool<LobbyGuide_KeyNodeRecord>.Release(toRelease13);
														}
													}
													else
													{
														GenericPool<LobbyGuide_OpenDialog>.Release(toRelease12);
													}
												}
												else
												{
													GenericPool<LobbyGuide_CheckCondition>.Release(toRelease11);
												}
											}
											else
											{
												GenericPool<LobbyGuide_Merge>.Release(toRelease10);
											}
										}
										else
										{
											GenericPool<LobbyGuide_CheckUIOpen>.Release(toRelease9);
										}
									}
									else
									{
										GenericPool<LobbyGuide_Split>.Release(toRelease8);
									}
								}
								else
								{
									GenericPool<LobbyGuide_WaitForUpdateTask>.Release(toRelease7);
								}
							}
							else
							{
								GenericPool<LobbyGuide_UIOpen>.Release(toRelease6);
							}
						}
						else
						{
							GenericPool<LobbyGuide_Mask>.Release(toRelease5);
						}
					}
					else
					{
						GenericPool<LobbyGuide_UIClickAllowMulti>.Release(toRelease4);
					}
				}
				else
				{
					GenericPool<LobbyGuide_UISilentClick>.Release(toRelease3);
				}
			}
			else
			{
				GenericPool<LobbyGuide_UIClose>.Release(toRelease2);
			}
		}
		else
		{
			GenericPool<LobbyGuide_CloseDialog>.Release(toRelease);
		}
	}
}
