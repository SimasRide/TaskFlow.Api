export interface TaskItem {
  id: number;
  title: string;
description: string;
priority: number;
IsCompleted: boolean;
createdAt: string;
DueDate: string | null;
}
export interface CreateTaskItem{
title: string;
description: string;
priority: number;
dueDate: string | null;
} 

export interface UpdateTaskItem{
  title: string;
  description: string;
  priority: number;
  isCompleted: boolean;
  dueDate: string | null;
}