#include <iostream>
#include <iomanip>
#include <limits>
#include <cmath>
#include <cstdint>

int main() {
    // The number in question
    uint64_t original = 4707442744860274760ULL;
    
    // Convert to double
    double as_double = static_cast<double>(original);
    
    // Convert back to uint64_t
    uint64_t back_to_uint64 = static_cast<uint64_t>(as_double);
    
    std::cout << "Original number: " << original << std::endl;
    std::cout << "As double: " << std::fixed << std::setprecision(0) << as_double << std::endl;
    std::cout << "Back to uint64_t: " << back_to_uint64 << std::endl;
    std::cout << "Difference: " << (original - back_to_uint64) << std::endl;
    std::cout << "Are they equal? " << (original == back_to_uint64 ? "YES" : "NO") << std::endl;
    
    // Check double precision limits
    std::cout << "\nDouble precision analysis:" << std::endl;
    std::cout << "Double max value: " << std::numeric_limits<double>::max() << std::endl;
    std::cout << "Double digits: " << std::numeric_limits<double>::digits10 << std::endl;
    std::cout << "Double mantissa bits: " << std::numeric_limits<double>::digits << std::endl;
    
    // Check if the number is within the range where double can represent all integers
    double max_exact_int = std::pow(2, std::numeric_limits<double>::digits);
    std::cout << "Max exact integer in double: " << std::fixed << std::setprecision(0) << max_exact_int << std::endl;
    std::cout << "Can represent all integers up to: " << (static_cast<uint64_t>(max_exact_int)) << std::endl;
    
    // Check if our number is within this range
    std::cout << "Is " << original << " <= " << static_cast<uint64_t>(max_exact_int) << "? " 
              << (original <= static_cast<uint64_t>(max_exact_int) ? "YES" : "NO") << std::endl;
    
    return 0;
}