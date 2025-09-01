# 测试Python脚本
import sys
import os
from datetime import datetime

print("=== Python代码编辑器测试 ===")
print(f"Python版本: {sys.version}")
print(f"当前时间: {datetime.now()}")
print(f"当前目录: {os.getcwd()}")

# 简单计算
numbers = [1, 2, 3, 4, 5]
total = sum(numbers)
print(f"数字列表: {numbers}")
print(f"总和: {total}")

# 循环示例
print("\n倒计时:")
for i in range(5, 0, -1):
    print(f"{i}...")

print("完成！")
print("Python代码编辑器运行正常！")
